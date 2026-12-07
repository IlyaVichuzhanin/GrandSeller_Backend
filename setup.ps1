# ============================================================
# GrandSeller :: modular monolith setup (idempotent, ASCII only)
#   powershell -ExecutionPolicy Bypass -File setup.ps1
# Close Visual Studio before running.
# ============================================================
$ErrorActionPreference = 'Continue'
$root = 'E:\grandseller\grandseller_backend'
Set-Location -LiteralPath $root

$Core     = 'buildingblocks/GrandSeller.Core'
$Infra    = 'buildingblocks/GrandSeller.Infrastructure'
$Defaults = 'buildingblocks/GrandSeller.ServiceDefaults'
$Api      = 'services/api'
$Worker   = 'services/worker'
$AppHost  = 'apphost/GrandSeller.AppHost'
$Modules  = 'Access','Catalog','Inventory','Pricing','Orders','Supplies','Shipments','Analytics'

Write-Host '=== 1. csproj files on disk ==='
Get-ChildItem -Recurse -Filter *.csproj |
    Where-Object { $_.FullName -notmatch '\\(obj|bin|_scratch|\.vs)\\' } |
    ForEach-Object { '  ' + $_.FullName.Replace($root + '\', '') }

$sln = Get-ChildItem -File | Where-Object { $_.Extension -in '.sln','.slnx' } | Select-Object -First 1
if (-not $sln) { throw 'solution file not found' }
Write-Host ('=== 2. solution: ' + $sln.Name + ' ===')

# 2a. remove stale entries: services/*, empty buildingblocks, missing files
$entries = (dotnet sln $sln.FullName list) | Select-Object -Skip 2 |
           ForEach-Object { $_.Trim() } | Where-Object { $_ }
foreach ($e in $entries) {
    $drop = ($e -match '^services[\\/]') -or
            ($e -match '^buildingblocks[\\/]GrandSeller\.(Auth|Contracts|Messaging)[\\/]') -or
            (-not (Test-Path (Join-Path $root $e)))
    if ($drop) { Write-Host ('  remove: ' + $e); dotnet sln $sln.FullName remove $e | Out-Null }
}

Write-Host '=== 3. move leftovers to _scratch ==='
$scratch = Join-Path '_scratch' (Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -ItemType Directory -Force $scratch | Out-Null
foreach ($p in 'services/identity','services/catalog','services/connectors','services/gateway',
               'buildingblocks/GrandSeller.Auth','buildingblocks/GrandSeller.Contracts',
               'buildingblocks/GrandSeller.Messaging',
               'apphost/GrandSeller.AppHost/aspire.config.json',
               'GrandSeller_Backend.csproj.user') {
    if (Test-Path $p) { Write-Host ('  move: ' + $p); Move-Item -LiteralPath $p -Destination $scratch -Force }
}

Write-Host '=== 4. ensure projects exist ==='
if (-not (Test-Path "$AppHost/GrandSeller.AppHost.csproj") -or -not (Test-Path "$Defaults/GrandSeller.ServiceDefaults.csproj")) {
    dotnet new install Aspire.ProjectTemplates | Out-Null
}
if (-not (Test-Path "$AppHost/GrandSeller.AppHost.csproj")) {
    dotnet new aspire-apphost -n GrandSeller.AppHost -o $AppHost | Out-Null
}
if (-not (Test-Path "$Defaults/GrandSeller.ServiceDefaults.csproj")) {
    dotnet new aspire-servicedefaults -n GrandSeller.ServiceDefaults -o $Defaults | Out-Null
}
if (-not (Test-Path "$Core/GrandSeller.Core.csproj")) {
    dotnet new classlib -n GrandSeller.Core -o $Core | Out-Null
}
if (-not (Test-Path "$Infra/GrandSeller.Infrastructure.csproj")) {
    dotnet new classlib -n GrandSeller.Infrastructure -o $Infra | Out-Null
}
if (-not (Test-Path "$Api/GrandSeller.Api.csproj")) {
    dotnet new web -n GrandSeller.Api -o $Api | Out-Null
}
if (-not (Test-Path "$Worker/GrandSeller.Worker.csproj")) {
    dotnet new worker -n GrandSeller.Worker -o $Worker | Out-Null
}
Remove-Item "$Core/Class1.cs","$Infra/Class1.cs" -Force -ErrorAction SilentlyContinue

Write-Host '=== 5. clean dead ProjectReference in AppHost ==='
$appHostCsproj = "$AppHost/GrandSeller.AppHost.csproj"
[xml]$proj = Get-Content $appHostCsproj
$dead = @($proj.SelectNodes('//ProjectReference') |
          Where-Object { $_.Include -match 'identity|catalog|connectors|gateway' })
foreach ($n in $dead) { $n.ParentNode.RemoveChild($n) | Out-Null }
if ($dead.Count) { $proj.Save((Resolve-Path $appHostCsproj)) }

Write-Host '=== 6. references ==='
dotnet add $Infra reference $Core
foreach ($p in $Api,$Worker) { dotnet add $p reference $Defaults $Infra $Core }
dotnet add $AppHost reference $Api $Worker

Write-Host '=== 7. module folders ==='
foreach ($m in $Modules) {
    foreach ($sub in 'Domain','Public','Application') {
        $d = "$Core/Modules/$m/$sub"
        New-Item -ItemType Directory -Force $d | Out-Null
        New-Item -ItemType File -Force "$d/.gitkeep" | Out-Null
    }
    $d2 = "$Infra/Persistence/$m"
    New-Item -ItemType Directory -Force $d2 | Out-Null
    New-Item -ItemType File -Force "$d2/.gitkeep" | Out-Null
}
foreach ($d in "$Core/Common","$Infra/Common","$Infra/Documents",
               "$Infra/Marketplaces/Ozon","$Infra/Marketplaces/Wb","$Infra/Marketplaces/Ym") {
    New-Item -ItemType Directory -Force $d | Out-Null
    New-Item -ItemType File -Force "$d/.gitkeep" | Out-Null
}

Write-Host '=== 8. packages ==='
foreach ($p in 'Microsoft.Extensions.DependencyInjection.Abstractions',
               'Microsoft.Extensions.Logging.Abstractions') { dotnet add $Core package $p | Out-Null }
foreach ($p in 'Aspire.Npgsql.EntityFrameworkCore.PostgreSQL','EFCore.NamingConventions',
               'Microsoft.Extensions.Http.Resilience','QuestPDF','ClosedXML') { dotnet add $Infra package $p | Out-Null }
foreach ($p in 'Microsoft.AspNetCore.OpenApi','Scalar.AspNetCore',
               'Microsoft.EntityFrameworkCore.Design','Aspire.StackExchange.Redis') { dotnet add $Api package $p | Out-Null }
foreach ($p in 'Aspire.StackExchange.Redis','Hangfire.AspNetCore','Hangfire.PostgreSql') { dotnet add $Worker package $p | Out-Null }
foreach ($p in 'Aspire.Hosting.PostgreSQL','Aspire.Hosting.Redis') { dotnet add $AppHost package $p | Out-Null }

Write-Host '=== 9. source files ==='
@'
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;

var builder = DistributedApplication.CreateBuilder(args);

var pgPassword = builder.AddParameter("pg-password", secret: true);

var postgres = builder.AddPostgres("postgres", password: pgPassword)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .WithPgAdmin();

var db = postgres.AddDatabase("grandseller");

var redis = builder.AddRedis("cache")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddProject("api", "../../services/api/GrandSeller.Api.csproj")
    .WithReference(db).WaitFor(db)
    .WithReference(redis)
    .WithExternalHttpEndpoints();

builder.AddProject("worker", "../../services/worker/GrandSeller.Worker.csproj")
    .WithReference(db).WaitFor(db)
    .WithReference(redis);

builder.Build().Run();
'@ | Set-Content "$AppHost/AppHost.cs" -Encoding UTF8

@'
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();
builder.Services.AddCors(o => o.AddPolicy("web", p =>
    p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseCors("web");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/api/v1/ping", () => Results.Ok(new { service = "api", at = DateTimeOffset.UtcNow }));

app.Run();
'@ | Set-Content "$Api/Program.cs" -Encoding UTF8

@'
using GrandSeller.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
'@ | Set-Content "$Worker/Program.cs" -Encoding UTF8

if (-not (Test-Path 'Directory.Build.props')) {
@'
<Project>
  <PropertyGroup>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <LangVersion>latest</LangVersion>
    <InvariantGlobalization>false</InvariantGlobalization>
  </PropertyGroup>
</Project>
'@ | Set-Content 'Directory.Build.props' -Encoding UTF8
}

Write-Host '=== 10. gitignore / ef tool / secrets ==='
if (-not (Test-Path '.gitignore')) { dotnet new gitignore | Out-Null }
if (-not (Select-String -Path '.gitignore' -Pattern '^_scratch/' -Quiet)) { Add-Content '.gitignore' "`n_scratch/" }
if (-not (Test-Path '.config/dotnet-tools.json')) { dotnet new tool-manifest | Out-Null }
dotnet tool install dotnet-ef 2>$null
dotnet user-secrets init --project $AppHost | Out-Null
dotnet user-secrets set "Parameters:pg-password" "Grandseller_dev_123" --project $AppHost | Out-Null

Write-Host '=== 11. solution + build ==='
foreach ($k in "$AppHost/GrandSeller.AppHost.csproj", "$Defaults/GrandSeller.ServiceDefaults.csproj",
               "$Core/GrandSeller.Core.csproj", "$Infra/GrandSeller.Infrastructure.csproj",
               "$Api/GrandSeller.Api.csproj", "$Worker/GrandSeller.Worker.csproj") {
    if (Test-Path $k) { dotnet sln $sln.FullName add $k | Out-Null }
}
dotnet restore
dotnet build

Write-Host '=== 12. final project list ==='
dotnet sln $sln.FullName list

if (Test-Path '.git') {
    git add -A
    git commit -m "refactor: modular monolith (Core modules + Infrastructure + Api + Worker)"
}