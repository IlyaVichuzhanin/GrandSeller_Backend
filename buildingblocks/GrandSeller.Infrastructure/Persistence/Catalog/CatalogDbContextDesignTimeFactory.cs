using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GrandSeller.Infrastructure.Persistence.Catalog;

/// Используется ТОЛЬКО инструментами dotnet ef (migrations add).
/// Живая БД не нужна: для построения модели соединение не открывается.
public sealed class CatalogDbContextDesignTimeFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    public CatalogDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("ConnectionStrings__grandseller")
                 ?? "Host=localhost;Port=5432;Database=grandseller;Username=postgres;Password=dev";

        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseNpgsql(cs, npg => npg.MigrationsHistoryTable("__ef_migrations_history", "catalog"))
            .UseSnakeCaseNamingConvention()
            .Options;

        return new CatalogDbContext(options);
    }
}