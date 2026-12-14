param([ValidateRange(1,65535)][int]$Port=8080,[ValidateSet('Debug','Release')][string]$Configuration='Release',[switch]$Qa)
Set-Location $PSScriptRoot
. "$PSScriptRoot\scripts\Launch.ps1"
if($Qa){. "$PSScriptRoot\scripts\Qa.ps1";Initialize-InfraPulseQa}
$api=Start-InfraPulseApi $Port $Configuration
$api.Id
