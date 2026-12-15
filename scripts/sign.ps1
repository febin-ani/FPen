param(
    [Parameter(Mandatory = $true)]
    [string]$TargetPath,

    [string]$Subject = "CN=Febin Ani, O=Febin Ani, E=feb.in1434@gmail.com",
    [string]$PfxPath = $env:CODESIGN_PFX_PATH,
    [string]$PfxPassword = $env:CODESIGN_PFX_PASSWORD,
    [string]$Thumbprint = $env:CODESIGN_THUMBPRINT,
    [switch]$CreateDevCertIfMissing
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $TargetPath)) {
    throw "Target binary not found: $TargetPath"
}

$cert = $null

if ($PfxPath -and (Test-Path $PfxPath)) {
    if ($PfxPassword) {
        $secPass = ConvertTo-SecureString -String $PfxPassword -AsPlainText -Force
        $cert = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2($PfxPath, $secPass)
    } else {
        $cert = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2($PfxPath)
    }
} elseif ($Thumbprint) {
    $cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert |
        Where-Object { $_.Thumbprint -eq $Thumbprint } |
        Select-Object -First 1
} else {
    $cert = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert |
        Where-Object { $_.Subject -like "*CN=Febin Ani*" } |
        Sort-Object NotAfter -Descending |
        Select-Object -First 1

    if (-not $cert -and $CreateDevCertIfMissing) {
        Write-Host "Creating local Authenticode code-signing certificate for $Subject ..."
        $cert = New-SelfSignedCertificate `
            -Type CodeSigningCert `
            -Subject $Subject `
            -FriendlyName "FPen Code Signing (Febin Ani)" `
            -CertStoreLocation "Cert:\CurrentUser\My" `
            -NotAfter (Get-Date).AddYears(5) `
            -HashAlgorithm SHA256
    }
}

if (-not $cert) {
    Write-Warning "No code-signing certificate available. Skipping Authenticode signature."
    exit 0
}

$timestampServers = @(
    "http://timestamp.digicert.com",
    "http://timestamp.sectigo.com",
    "http://tsa.starfieldtech.com"
)

$signed = $null
foreach ($tsa in $timestampServers) {
    try {
        $sig = Set-AuthenticodeSignature -FilePath $TargetPath -Certificate $cert -HashAlgorithm SHA256 -TimestampServer $tsa
        if ($sig.Status -eq "Valid" -or $sig.Status -eq "UnknownError") {
            $signed = $sig
            break
        }
    } catch {
        Write-Warning "Timestamp server $tsa failed: $($_.Exception.Message)"
    }
}

if (-not $signed) {
    $signed = Set-AuthenticodeSignature -FilePath $TargetPath -Certificate $cert -HashAlgorithm SHA256
}

Write-Host "Signer   :" $signed.SignerCertificate.Subject
Write-Host "Thumb    :" $signed.SignerCertificate.Thumbprint
if ($signed.TimeStamperCertificate) {
    Write-Host "Timestamp:" $signed.TimeStamperCertificate.Subject
}
Write-Host "Status   :" $signed.Status "-" $signed.StatusMessage
