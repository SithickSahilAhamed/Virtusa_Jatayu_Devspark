param([switch]$Browser,[switch]$Full,[switch]$Transitions,[switch]$Handoff,[switch]$SprintTwo)
Set-Location (Join-Path $PSScriptRoot '..')
. "$PSScriptRoot\Qa.ps1"
. "$PSScriptRoot\Launch.ps1"
function Assert-InfraPulseExit { if($LASTEXITCODE){throw "Verification failed ($LASTEXITCODE)"} }
if($Full){
    npm.cmd run build
    Assert-InfraPulseExit
    npm.cmd test
    Assert-InfraPulseExit
    npm.cmd run startup
    Assert-InfraPulseExit
    Push-Location ai-service
    try{..\.venv\Scripts\python.exe -m pytest -q;Assert-InfraPulseExit} finally{Pop-Location}
    dotnet build backend -c Release -o backend/bin/S01/net10.0
    Assert-InfraPulseExit
    Initialize-InfraPulseQa -Dry
    dotnet ef migrations has-pending-model-changes --project backend --configuration S01 --no-build
    Assert-InfraPulseExit
    $Handoff=$true
    $Transitions=$true
    $Browser=$true
}
Initialize-InfraPulseQa
$env:AI_SERVICE_URL='http://127.0.0.1:8114'
$env:S01_BROWSER='1'
if($Transitions){
    $env:S01_RUN=[guid]::NewGuid().ToString('N')
    Set-InfraPulseFixturePasswords
    dotnet backend/bin/S01/net10.0/InfraPulse.dll --policy-check
    Assert-InfraPulseExit
}
if($SprintTwo){
    Set-InfraPulseFixturePasswords
    $env:S01_auditor=[guid]::NewGuid().ToString('N')
    $env:S01_contract=[guid]::NewGuid().ToString('N')
    dotnet backend/bin/S01/net10.0/InfraPulse.dll --s02-check
    Assert-InfraPulseExit
}
$api=Start-InfraPulseApi 8181 Release
try{
    Set-InfraPulseFixturePasswords
    if($SprintTwo){
        node tests/assurance.mjs
        Assert-InfraPulseExit
        node tests/parties.mjs
        Assert-InfraPulseExit
    }
    node tests/registration.mjs
    Assert-InfraPulseExit
    node tests/routes.mjs
    Assert-InfraPulseExit
    if($Full){node --input-type=module -e "await Promise.all([import('./tests/access.mjs'),import('./tests/expiry.mjs')])"}
    else {node tests/access.mjs}
    Assert-InfraPulseExit
    if($Browser){node tests/startup.mjs;Assert-InfraPulseExit}
    if($Transitions){node tests/transitions.mjs;Assert-InfraPulseExit}
    if($Handoff){
        $prior=$env:S01_RUN
        $env:S01_RUN=[guid]::NewGuid().ToString('N')
        dotnet backend/bin/S01/net10.0/InfraPulse.dll --policy-check
        Assert-InfraPulseExit
        node tests/startup.mjs dist/frontend/browser --handoff
        Assert-InfraPulseExit
        node tests/startup.mjs dist/frontend/browser --role-change
        Assert-InfraPulseExit
        $env:S01_RUN=$prior
    }
}finally{if(!$api.HasExited){$api.Kill();$api.WaitForExit()}}

if($Transitions){
    $env:JWT_ACCESS_TOKEN_EXPIRATION_MS='4000'
    $api=Start-InfraPulseApi 8181 Release
    try{
        node tests/expiry.mjs --access
        Assert-InfraPulseExit
        dotnet backend/bin/S01/net10.0/InfraPulse.dll --policy-check --verify
        Assert-InfraPulseExit
    }finally{if(!$api.HasExited){$api.Kill();$api.WaitForExit()}}
}
