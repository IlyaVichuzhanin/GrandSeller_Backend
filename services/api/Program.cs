using GrandSeller.Infrastructure;
using GrandSeller.Infrastructure.Persistence.Catalog;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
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

app.Run();