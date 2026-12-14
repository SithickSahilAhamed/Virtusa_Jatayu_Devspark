param([int]$Port=8080,[ValidateSet('Debug','Release')][string]$Configuration='Release')
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$env:DOTNET_ROOT="$PSScriptRoot\.dotnet"
$env:Path="$env:DOTNET_ROOT;$env:Path"
$env:SERVER_PORT=$Port
$env:AI_SERVICE_URL="http://127.0.0.1:8014"
if ($env:SEED_DEMO_DATA -eq 'true' -or !(Test-Path -LiteralPath "$PSScriptRoot\frontend\public\local.js")) {
# Reuse only the supplied local demo accounts. No real admin secret is exposed to the browser.
$source=Get-Content -LiteralPath reference/src/pages/LoginPage.tsx -Raw
$demo=[regex]::Matches($source,"password: '([^']+)'")
if(!$env:INFRAPULSE_ADMIN_PASSWORD){$env:INFRAPULSE_ADMIN_PASSWORD=$demo[0].Groups[1].Value}
$env:INFRAPULSE_DEMO_PASSWORD=$demo[1].Groups[1].Value
$public=@{admin=$demo[0].Groups[1].Value;other=$env:INFRAPULSE_DEMO_PASSWORD}|ConvertTo-Json -Compress
[IO.File]::WriteAllText("$PSScriptRoot\frontend\public\local.js","window.infraDemo=$public")
}
Set-Location backend
$p=Start-Process "$env:DOTNET_ROOT\dotnet.exe" -ArgumentList "bin/$Configuration/net10.0/InfraPulse.dll" -WindowStyle Hidden -PassThru -RedirectStandardOutput "$PSScriptRoot\api-$Port.log" -RedirectStandardError "$PSScriptRoot\api-$Port.err"
$p.Id