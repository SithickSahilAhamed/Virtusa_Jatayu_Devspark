param([switch]$Browser,[switch]$Reuse,[switch]$Build)
Set-Location (Join-Path $PSScriptRoot '..')
. "$PSScriptRoot/Qa.ps1"
. "$PSScriptRoot/Launch.ps1"
Initialize-InfraPulseQa
Set-InfraPulseFixturePasswords
function Assert-SprintExit {if($LASTEXITCODE){throw "Sprint 03 verification stopped ($LASTEXITCODE)"}}
$env:S02_MOBILE_PORT='8182'
$env:S01_BROWSER='1'
$env:S03_DIR=Join-Path $env:LOCALAPPDATA 'InfraPulse QA S03'
[IO.Directory]::CreateDirectory($env:S03_DIR)|Out-Null
if($Build){
    dotnet build backend -c Release -o backend/bin/S02/net10.0
    Assert-SprintExit
    npm.cmd run build
    Assert-SprintExit
}
if(!$Reuse){
    $env:S03_RUN="q"+[guid]::NewGuid().ToString("N").Substring(0,8)
    $env:S03_PASS=[guid]::NewGuid().ToString('N')
    dotnet backend/bin/S02/net10.0/InfraPulse.dll --s03-fixture
    Assert-SprintExit
    $env:S03_PASS|ConvertTo-SecureString -AsPlainText -Force|ConvertFrom-SecureString|Set-Content "$env:S03_DIR/scenario.dpapi"
    Set-Content "$env:S03_DIR/scenario.id" $env:S03_RUN
}else{
    $env:S03_RUN=Get-Content "$env:S03_DIR/scenario.id"
    $env:S03_PASS=[Net.NetworkCredential]::new('',(Get-Content "$env:S03_DIR/scenario.dpapi"|ConvertTo-SecureString)).Password
}
function Invoke-SprintApi([string]$Phase){
    $child=Start-InfraPulseApi 8182 S02
    try{
        node tests/s03.mjs $Phase
        Assert-SprintExit
        if($Browser){
            node tests/startup.mjs dist/frontend/browser --s03 $Phase
            Assert-SprintExit
        }
    }finally{if(!$child.HasExited){$child.Kill();$child.WaitForExit()}}
}
if(!$Reuse){Invoke-SprintApi 'exercise'}
dotnet backend/bin/S02/net10.0/InfraPulse.dll --s03-rollback
Assert-SprintExit
Invoke-SprintApi 'reopen'
