$ErrorActionPreference='Stop'
$secretPath=Join-Path $env:LOCALAPPDATA 'InfraPulse-S01-v1.clixml'
function Initialize-InfraPulseQa([switch]$Create,[switch]$Dry) {
    $env:DOTNET_ENVIRONMENT='QA'
    $env:ASPNETCORE_ENVIRONMENT='QA'
    $env:ConnectionStrings__InfraPulse='Server=.\SQLEXPRESS;Database=InfraPulse_S01_Sandbox;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=4'
    if($Dry){$env:INFRAPULSE_JWT_SECRET=[guid]::NewGuid().ToString()+[guid]::NewGuid().ToString();return}
    if (!(Test-Path -LiteralPath $secretPath)) {
        if(!$Create){throw 'QA credentials missing. Run approved provisioning first.'}
        $values=@{}
        foreach($id in 'admin','officer','reviewer','alternate','disabled','submitter','vendorA','vendorB','finance','jwt','factor'){
            $bytes=New-Object byte[] 48
            [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
            $values[$id]=ConvertTo-SecureString ([Convert]::ToBase64String($bytes)) -AsPlainText -Force
        }
        $values | Export-Clixml -LiteralPath $secretPath -NoClobber
    }
    $vault=Import-Clixml -LiteralPath $secretPath
    $env:INFRAPULSE_JWT_SECRET=[Net.NetworkCredential]::new('',$vault.jwt).Password
    $env:INFRAPULSE_QA_FACTOR=[Net.NetworkCredential]::new('',$vault.factor).Password
}
function Set-InfraPulseFixturePasswords {
    $vault=Import-Clixml -LiteralPath $secretPath
    foreach($id in $vault.Keys){
        if($id -notin 'jwt','factor'){[Environment]::SetEnvironmentVariable("S01_$id",[Net.NetworkCredential]::new('',$vault[$id]).Password)}
    }
}
