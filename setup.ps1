
$ErrorActionPreference = "Stop"

# Projectlocatie
$projectPath = Join-Path $PSScriptRoot "MyApi\MyApi.csproj"

if (-not (Test-Path $projectPath)) {
    throw "MyApi.csproj niet gevonden: $projectPath"
}

Write-Host "`nCargoHubAPI JWT-configuratie controleren..." -ForegroundColor Cyan

# Bestaande User Secrets ophalen (niet op het scherm tonen)
$existingSecrets = (& dotnet user-secrets list --project $projectPath 2>&1 | Out-String)

if ($LASTEXITCODE -ne 0) {
    throw "User Secrets konden niet worden gelezen."
}

# Issuer controleren
if ($existingSecrets -notmatch '(?m)^Jwt:Issuer\s*=') {
    dotnet user-secrets set "Jwt:Issuer" "CargoHubAPI" --project $projectPath
    if ($LASTEXITCODE -ne 0) { throw "Issuer opslaan mislukt." }
    Write-Host "JWT Issuer aangemaakt." -ForegroundColor Green
}
else {
    Write-Host "JWT Issuer bestaat al." -ForegroundColor Yellow
}

# Audience controleren
if ($existingSecrets -notmatch '(?m)^Jwt:Audience\s*=') {
    dotnet user-secrets set "Jwt:Audience" "CargoHubAPI" --project $projectPath
    if ($LASTEXITCODE -ne 0) { throw "Audience opslaan mislukt." }
    Write-Host "JWT Audience aangemaakt." -ForegroundColor Green
}
else {
    Write-Host "JWT Audience bestaat al." -ForegroundColor Yellow
}

# JWT Secret controleren
if ($existingSecrets -notmatch '(?m)^Jwt:Secret\s*=') {
    $bytes = New-Object byte[] 64
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()

    try {
        $rng.GetBytes($bytes)
        $secret = [Convert]::ToBase64String($bytes)

        dotnet user-secrets set "Jwt:Secret" $secret --project $projectPath

        if ($LASTEXITCODE -ne 0) {
            throw "JWT Secret opslaan mislukt."
        }
    }
    finally {
        $rng.Dispose()
        Remove-Variable secret -ErrorAction SilentlyContinue
        Remove-Variable bytes -ErrorAction SilentlyContinue
        Remove-Variable rng -ErrorAction SilentlyContinue
    }

    Write-Host "Nieuwe JWT Secret gegenereerd en opgeslagen." -ForegroundColor Green
}
else {
    Write-Host "JWT Secret bestaat al. Geen nieuwe sleutel gegenereerd." -ForegroundColor Yellow
}

Write-Host "`nJWT-configuratie is klaar!" -ForegroundColor Green
