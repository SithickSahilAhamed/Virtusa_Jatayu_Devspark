. "$PSScriptRoot\Tools.ps1"
$ErrorActionPreference='Stop'
function Assert-InfraPulsePort([int]$Port){
    if($Port -in [Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners().Port){throw "PORT_BUSY $Port. Stop your own listener."}
}
function Wait-InfraPulse([string]$Url,$Child){
    for($n=0;$n -lt 90;$n++){
        if($Child.HasExited){throw "SERVICE_EXIT $($Child.ExitCode). Check SETUP.md."}
        try {
            $response=Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 2
            if($response.StatusCode -eq 200){Write-Host "$Url ready";return}
        }catch{}
        Start-Sleep -Milliseconds 600
    }
    throw 'SETUP_TIMEOUT. Check database migrations and service configuration.'
}
function Start-InfraPulseApi([int]$Port,[string]$Configuration){
    Assert-InfraPulsePort $Port
    $env:SERVER_PORT=$Port
    if($Configuration -eq 'Release'){$Configuration='S01'}
    $dll="backend/bin/$Configuration/net10.0/InfraPulse.dll"
    if(!(Test-Path -LiteralPath $dll)){throw 'Build the API first.'}
    & dotnet $dll --validate | Out-Host
    if($LASTEXITCODE){throw 'SETUP_INVALID. Check required environment variables and SQL target.'}
    $api=Start-Process dotnet -ArgumentList $dll -WorkingDirectory $PWD.Path -PassThru -WindowStyle Hidden -RedirectStandardOutput "$PSScriptRoot/../startup-$Port.log" -RedirectStandardError "$PSScriptRoot/../startup-$Port.err"
    try{
        Wait-InfraPulse "http://127.0.0.1:$Port/api/health/setup" $api
        Wait-InfraPulse "http://127.0.0.1:$Port/api/health" $api
        return $api
    }catch{if(!$api.HasExited){$api.Kill()};throw}
}
