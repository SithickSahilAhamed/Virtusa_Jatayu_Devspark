param([switch]$Qa,[switch]$NoAi,[switch]$Smoke)
Set-Location $PSScriptRoot
. "$PSScriptRoot\scripts\Launch.ps1"
if($Qa){. "$PSScriptRoot\scripts\Qa.ps1";Initialize-InfraPulseQa}
foreach($tool in 'dotnet','node'){Get-Command $tool -ErrorAction Stop|Out-Null}
if(!(Test-Path node_modules/@angular/cli/bin/ng.js)){throw 'Run npm ci first.'}
$web=3000
$port=8080
$proxy='proxy.json'
if($Qa){$web=3101;$port=8181;$proxy='proxy.qa.json'}
Assert-InfraPulsePort $web
Assert-InfraPulsePort $port
$aiPort=8014
if($Qa){$aiPort=8114}
$env:AI_SERVICE_URL="http://127.0.0.1:$aiPort"
$owned=@()
try{
    dotnet build backend -c Release --nologo -o backend/bin/S01/net10.0
    if($LASTEXITCODE){exit $LASTEXITCODE}
    $api=Start-InfraPulseApi $port Release
    $owned+=$api
    foreach($key in 'INFRAPULSE_JWT_SECRET','INFRAPULSE_QA_FACTOR','ConnectionStrings__InfraPulse'){[Environment]::SetEnvironmentVariable($key,$null)}
    if(!$NoAi){
        try{
            Assert-InfraPulsePort $aiPort
            $ai=Start-Process "$PSScriptRoot\.venv\Scripts\python.exe" -ArgumentList "-m uvicorn app.main:app --host 127.0.0.1 --port $aiPort" -WorkingDirectory "$PSScriptRoot\ai-service" -PassThru -WindowStyle Hidden
            $owned+=$ai
            Wait-InfraPulse "http://127.0.0.1:$aiPort/health" $ai
        }catch{Write-Warning 'Optional AI unavailable. Sign-in remains available.'}
    }
    $ui=Start-Process node -ArgumentList "node_modules/@angular/cli/bin/ng.js serve --no-live-reload --port $web --proxy-config $proxy" -WorkingDirectory $PSScriptRoot -PassThru -WindowStyle Hidden
    $owned+=$ui
    Wait-InfraPulse "http://127.0.0.1:$web/login" $ui
    Wait-InfraPulse "http://127.0.0.1:$web/api/health/setup" $ui
    Write-Host "Open http://127.0.0.1:$web/login. Ctrl+C stops this run."
    if(!$Smoke){
        while(!$api.HasExited -and !$ui.HasExited){Start-Sleep -Seconds 1}
        throw 'Required service exited.'
    }
} finally {foreach($p in $owned){if(!$p.HasExited){$p.Kill()}}}
