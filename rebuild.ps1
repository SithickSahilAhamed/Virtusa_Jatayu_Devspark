param([int]$Port=8084)
$ErrorActionPreference='Stop'
if($Port -eq 8084){
    $env:ConnectionStrings__InfraPulse = 'Server=.\SQLEXPRESS;Database=InfraPulse_Migrated_QA_20261214;Integrated Security=True;TrustServerCertificate=True'

}
$env:DOTNET_ROOT="$PSScriptRoot\.dotnet"
$env:Path="$env:DOTNET_ROOT;$env:Path"
Set-Location $PSScriptRoot
foreach($listener in Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue){
 $process=Get-CimInstance Win32_Process -Filter "ProcessId=$($listener.OwningProcess)"
 if($process.ExecutablePath -eq "$env:DOTNET_ROOT\dotnet.exe" -and $process.CommandLine -match 'InfraPulse\.dll'){ Stop-Process -Id $listener.OwningProcess }
 else { throw "Port $Port already in use" }
}
dotnet build backend --no-restore > build.log
Get-Content build.log -Tail 10
if($LASTEXITCODE){throw 'Debug build failed'}
& .\start-api.ps1 -Port $Port -Configuration Debug
Set-Location $PSScriptRoot
for($attempt=0;$attempt -lt 45;$attempt++){
    try {
        $status = Invoke-WebRequest -UseBasicParsing -Uri "http://127.0.0.1:$Port/api/health" -TimeoutSec 3
        if($status.StatusCode -eq 200){Write-Host "API listening on $Port";return}
    } catch {Start-Sleep -Seconds 1}
}
throw "API did not respond on $Port"
