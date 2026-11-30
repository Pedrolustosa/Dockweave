$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root 'DockweaveServer/src/Dockweave.API'
$envFile = Join-Path $root '.env'

if (Test-Path $envFile) {
    Get-Content $envFile | ForEach-Object {
        if ($_ -match '^\s*([^#=\s][^=]*)=(.*)$') {
            [Environment]::SetEnvironmentVariable($Matches[1].Trim(), $Matches[2].Trim(), 'Process')
        }
    }
}

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'dotnet SDK not found'
}

function Set-Secret([string]$Key, [string]$Value) {
    if ($Value) {
        dotnet user-secrets set $Key $Value --project $project | Out-Null
        Write-Host "set $Key"
    }
}

$jwt = [Environment]::GetEnvironmentVariable('Jwt__Secret')
if (-not $jwt) {
    $bytes = New-Object byte[] 48
    [System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
    $jwt = [Convert]::ToBase64String($bytes)
}

Set-Secret 'Jwt:Secret' $jwt
Set-Secret 'Seed:Admin:Password' ([Environment]::GetEnvironmentVariable('Seed__Admin__Password'))
Set-Secret 'Seed:User:Password' ([Environment]::GetEnvironmentVariable('Seed__User__Password'))
Set-Secret 'Email:Password' ([Environment]::GetEnvironmentVariable('Email__Password'))
Set-Secret 'Routing:ApiKey' ([Environment]::GetEnvironmentVariable('Routing__ApiKey'))
