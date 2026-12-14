$ErrorActionPreference='Stop'
$local=Join-Path $PSScriptRoot '..\.dotnet'
if(Test-Path -LiteralPath "$local\dotnet.exe"){
    $env:DOTNET_ROOT=(Resolve-Path -LiteralPath $local).Path
    $env:Path="$env:DOTNET_ROOT;$env:Path"
}
if(!(Get-Command dotnet -ErrorAction SilentlyContinue) -or !((dotnet --list-sdks) -match '^10\.')){
    throw 'SDK_REQUIRED. Install the .NET 10 SDK and add its directory to PATH.'
}
