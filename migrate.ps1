$ErrorActionPreference='Stop'
$env:DOTNET_ROOT="$PSScriptRoot\.dotnet"
$env:Path="$env:DOTNET_ROOT;$env:Path"
Set-Location "$PSScriptRoot\backend"
dotnet tool run dotnet-ef database update *> ..\migration.log
Get-Content ..\migration.log -Tail 12
exit $LASTEXITCODE