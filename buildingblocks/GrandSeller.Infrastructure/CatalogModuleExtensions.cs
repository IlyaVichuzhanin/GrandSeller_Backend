using GrandSeller.Core.Modules.Catalog.Public;
using GrandSeller.Infrastructure.Persistence.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GrandSeller.Infrastructure;

public static class CatalogModuleExtensions
{
    public static IServiceCollection AddCatalogModule(this IServiceCollection s, IConfiguration cfg)
    {
        var cs = cfg.GetConnectionString("grandseller")
                 ?? throw new InvalidOperationException("ConnectionStrings:grandseller is missing");

        s.AddDbContext<CatalogDbContext>(o => o
            .UseNpgsql(cs, npg => npg.MigrationsHistoryTable("__ef_migrations_history", "catalog"))
            .UseSnakeCaseNamingConvention());

        s.AddScoped<ICatalogApi, CatalogService>();
        return s;
    }
}