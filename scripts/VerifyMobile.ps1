param([switch]$Build,[string]$Bundle="dist/frontend/browser")
Set-Location (Join-Path $PSScriptRoot '..')
. "$PSScriptRoot\Qa.ps1"
. "$PSScriptRoot\Launch.ps1"
Initialize-InfraPulseQa
if($Build){
    npm.cmd run build
    if($LASTEXITCODE){throw 'Production UI build failed'}
    dotnet build backend -c Release -o backend/bin/S01/net10.0
    if($LASTEXITCODE){throw 'Release build failed'}
}
Set-InfraPulseFixturePasswords
$env:S01_BROWSER='1'
$env:S02_MOBILE_PORT='8182'
$api=Start-InfraPulseApi 8182 Release
try {
    node tests/startup.mjs $Bundle --mobile
    if($LASTEXITCODE){throw 'Mobile checks failed. Inspect the local matrix.'}
}finally{
    if(!$api.HasExited){$api.Kill();$api.WaitForExit()}
}
