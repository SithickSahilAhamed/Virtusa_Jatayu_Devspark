$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$env:DOTNET_ROOT="$PSScriptRoot\.dotnet"
$env:Path="$env:DOTNET_ROOT;$env:Path"
function Test-InfraPulsePort([int]$Port) {
    [bool](Get-NetTCPConnection -State Listen -LocalPort $Port -ErrorAction SilentlyContinue)
}
function Wait-InfraPulseHealth([string]$Url){
    for($attempt=0;$attempt -lt 45;$attempt++){
        try {
            $result=Invoke-WebRequest -UseBasicParsing -Uri $Url -TimeoutSec 3
            if($result.StatusCode -eq 200){Write-Host "$Url OK";return}
        } catch {Start-Sleep -Seconds 1}
    }
    throw "Service did not respond at $Url. Check local log and err files."
}
if(!(Test-InfraPulsePort 8014)){
    Start-Process '.\.venv\Scripts\python.exe' -ArgumentList '-m uvicorn app.main:app --host 127.0.0.1 --port 8014' -WorkingDirectory "$PSScriptRoot\ai-service" -WindowStyle Hidden -RedirectStandardOutput "$PSScriptRoot\ai-8014.log" -RedirectStandardError "$PSScriptRoot\ai-8014.err"
}
Wait-InfraPulseHealth 'http://127.0.0.1:8014/health'
if(!(Test-InfraPulsePort 8080)){
    dotnet build backend -c Release --no-restore
    if($LASTEXITCODE){throw 'API build failed'}
    & .\start-api.ps1 -Port 8080
    Set-Location $PSScriptRoot
}
Wait-InfraPulseHealth 'http://127.0.0.1:8080/api/health'
if(!(Test-InfraPulsePort 3000)){
    Start-Process node -ArgumentList 'node_modules/@angular/cli/bin/ng.js serve --no-live-reload' -WorkingDirectory $PSScriptRoot -WindowStyle Hidden -RedirectStandardOutput "$PSScriptRoot\ng.log" -RedirectStandardError "$PSScriptRoot\ng.err"
}
Wait-InfraPulseHealth 'http://127.0.0.1:3000/'
Wait-InfraPulseHealth 'http://127.0.0.1:3000/api/health'
Wait-InfraPulseHealth 'http://127.0.0.1:3000/ai-api/health'