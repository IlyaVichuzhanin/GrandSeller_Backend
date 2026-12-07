# ============================================================
# GrandSeller :: align package versions with net10.0 LTS
#   powershell -ExecutionPolicy Bypass -File fix.ps1
# ============================================================
$ErrorActionPreference = 'Continue'
Set-Location -LiteralPath 'E:\grandseller\grandseller_backend'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$Api     = 'services/api'
$Worker  = 'services/worker'
$Core    = 'buildingblocks/GrandSeller.Core'
$Infra   = 'buildingblocks/GrandSeller.Infrastructure'
$AppHost = 'apphost/GrandSeller.AppHost'

function Get-StableVersion([string]$id, [string]$prefix) {
    $u = 'https://api.nuget.org/v3-flatcontainer/' + $id.ToLower() + '/index.json'
    $v = (Invoke-RestMethod -Uri $u).versions |
         Where-Object { $_ -like ($prefix + '*') -and $_ -notmatch '-' }
    if (-not $v) { return $null }
    return ($v | Select-Object -Last 1)
}

Write-Host '=== 1. installed SDKs ==='
dotnet --list-sdks

Write-Host '=== 2. pin SDK via global.json ==='
$sdk10 = (dotnet --list-sdks) | ForEach-Object { ($_ -split ' ')[0] } |
         Where-Object { $_ -like '10.0.*' } | Select-Object -Last 1
if ($sdk10 -and -not (Test-Path 'global.json')) {
    ('{ "sdk": { "version": "' + $sdk10 + '", "rollForward": "latestFeature" } }') |
        Set-Content 'global.json' -Encoding UTF8
    Write-Host ('  global.json -> ' + $sdk10)
}

Write-Host '=== 3. target framework of Api ==='
$tfm = ([xml](Get-Content "$Api/GrandSeller.Api.csproj")).Project.PropertyGroup.TargetFramework
if (-not $tfm) { $tfm = 'net10.0' }
$prefix = ($tfm -replace '^net', '') + '.'
Write-Host ('  tfm=' + $tfm + '  package prefix=' + $prefix)

Write-Host '=== 4. pin Microsoft.AspNetCore.OpenApi to TFM major ==='
$v = Get-StableVersion 'Microsoft.AspNetCore.OpenApi' $prefix
if ($v) { Write-Host ('  -> ' + $v); dotnet add $Api package Microsoft.AspNetCore.OpenApi --version $v | Out-Null }

Write-Host '=== 5. align EF Core Design with resolved EF Core in Infrastructure ==='
$efLine = (dotnet list $Infra package --include-transitive) |
          Select-String '>\s+Microsoft\.EntityFrameworkCore\s+(\d+\.\d+\.\d+)' | Select-Object -First 1
$efVer = $null
if ($efLine) { $efVer = [regex]::Match($efLine.ToString(), '>\s+Microsoft\.EntityFrameworkCore\s+(\d+\.\d+\.\d+)').Groups[1].Value }
if (-not $efVer) { $efVer = Get-StableVersion 'Microsoft.EntityFrameworkCore.Design' $prefix }
Write-Host ('  EF Core resolved = ' + $efVer)
if ($efVer) { dotnet add $Api package Microsoft.EntityFrameworkCore.Design --version $efVer | Out-Null }

Write-Host '=== 6. kill NU1903 (Newtonsoft.Json from Hangfire) ==='
$nj = Get-StableVersion 'Newtonsoft.Json' '13.0.'
if ($nj) { Write-Host ('  -> ' + $nj); dotnet add $Worker package Newtonsoft.Json --version $nj | Out-Null }

Write-Host '=== 7. dotnet-ef: manifest location + version ==='
if ((Test-Path 'dotnet-tools.json') -and -not (Test-Path '.config/dotnet-tools.json')) {
    New-Item -ItemType Directory -Force '.config' | Out-Null
    Move-Item 'dotnet-tools.json' '.config/dotnet-tools.json' -Force
    Write-Host '  manifest moved to .config/dotnet-tools.json'
}
$efPrefix = if ($efVer) { ($efVer -split '\.')[0] + '.' + ($efVer -split '\.')[1] + '.' } else { $prefix }
$efTool = Get-StableVersion 'dotnet-ef' $efPrefix
if ($efTool) { Write-Host ('  dotnet-ef -> ' + $efTool); dotnet tool update dotnet-ef --local --version $efTool | Out-Null }

Write-Host '=== 8. resolved versions (check for 11.x leftovers) ==='
dotnet list $Infra package --include-transitive | Select-String 'EntityFrameworkCore|Npgsql|Aspire'
dotnet list $Api package | Select-String 'OpenApi|EntityFrameworkCore|Scalar'
dotnet list $AppHost package | Select-String 'Aspire'

Write-Host '=== 9. build ==='
dotnet build

if ($LASTEXITCODE -eq 0) {
    Write-Host '=== 10. commit ==='
    git add -A
    git commit -m "chore: pin packages to net10.0, fix Newtonsoft.Json advisory, global.json"
    Write-Host 'OK. Run: dotnet run --project apphost/GrandSeller.AppHost'
} else {
    Write-Host 'BUILD FAILED - send the output above'
}