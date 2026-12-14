param(
    [Parameter(Mandatory)][ValidateSet('admin','officer','reviewer','alternate','submitter','vendorA','vendorB','finance','disabled')][string]$Member,
    [Parameter(Mandatory)][ValidateSet('Password','Verification')][string]$Field)
. "$PSScriptRoot\Qa.ps1"
$vault=Import-Clixml -LiteralPath $secretPath
$memberKey=$vault.Keys | Where-Object {$_ -eq $Member}
if($Field -eq 'Password'){
    Set-Clipboard -Value ([Net.NetworkCredential]::new('',$vault[$memberKey]).Password)
}else{
    $encoding=[Text.Encoding]::UTF8
    $key=$encoding.GetBytes([Net.NetworkCredential]::new('',$vault.factor).Password)
    $mac=[Security.Cryptography.HMACSHA256]::new($key)
    try{
        $slot=[math]::Floor([DateTimeOffset]::UtcNow.ToUnixTimeSeconds()/30)
        $hash=$mac.ComputeHash($encoding.GetBytes("s01-${memberKey}:$slot"))
        Set-Clipboard -Value (([BitConverter]::ToString($hash) -replace '-','').Substring(0,12).ToLowerInvariant())
    }finally{$mac.Dispose()}
}
Write-Host 'Paste on the isolated QA desktop only. Clear the clipboard after use.'
