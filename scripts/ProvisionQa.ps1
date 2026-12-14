param([Parameter(Mandatory)][ValidateSet('QA')][string]$Environment,
    [Parameter(Mandatory)][ValidateSet('S01-v1')][string]$Fixture,
    [string]$Database='InfraPulse_S01_Sandbox',[string]$Instance='.\SQLEXPRESS',
    [switch]$Apply,[switch]$Rehearse)
. "$PSScriptRoot\Qa.ps1"
if($Database -cne 'InfraPulse_S01_Sandbox' -or $Instance -cne '.\SQLEXPRESS'){throw 'QA_TARGET_DENIED before connecting'}
if($Rehearse -and !$Apply){throw 'Rehearsal requires Apply and a new database'}
. "$PSScriptRoot\Tools.ps1"
Set-Location (Join-Path $PSScriptRoot '..')
Write-Host "Operator selection $Environment $Instance $Database $Fixture"
dotnet build backend -c Release --nologo -o backend/bin/S01/net10.0
if($LASTEXITCODE){exit $LASTEXITCODE}
if($Apply){
    Initialize-InfraPulseQa -Create
    Set-InfraPulseFixturePasswords
    $mode='--provision'
} else {
    Initialize-InfraPulseQa -Dry
    $mode='--dry-run'
}
$extra=@()
if($Rehearse){$extra+='--rehearse'}
dotnet backend/bin/S01/net10.0/InfraPulse.dll $mode @extra
exit $LASTEXITCODE
