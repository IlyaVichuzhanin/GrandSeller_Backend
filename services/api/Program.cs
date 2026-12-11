using GrandSeller.Infrastructure;
using GrandSeller.Infrastructure.Common;
using GrandSeller.Infrastructure.Marketplaces.Ozon;
using GrandSeller.Infrastructure.Persistence.Catalog;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Configuration.AddEnvFileFromRepoRoot();
builder.Services.AddCatalogModule(builder.Configuration);
builder.Services.AddOzonIntegration(builder.Configuration);

builder.Services.AddCatalogModule(builder.Configuration);   // ← вот эта строка и была пропущена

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

    // Применяем миграции при старте, используя РЕАЛЬНЫЙ connection string от Aspire.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    await db.Database.MigrateAsync();
}

app.MapGet("/api/v1/ping", () => Results.Ok(new { service = "api", at = DateTimeOffset.UtcNow }));

app.MapPost("/api/v1/catalog/sync/ozon",
    async (OzonProductSyncService svc, CancellationToken ct) => Results.Ok(await svc.RunAsync(ct)));

app.MapGet("/api/v1/products", async (CatalogDbContext db, CancellationToken ct) =>
    await db.Products.AsNoTracking()
        .Select(p => new {
            p.Id,
            p.Sku,
            p.Name,
            p.LengthMm,
            p.WidthMm,
            p.HeightMm,
            p.WeightG,
            Listings = p.Listings.Select(l => new { l.ExternalOfferId, l.ExternalSku, l.ExternalProductId, l.IsActive })
        })
        .Take(200).ToListAsync(ct));

app.Run();