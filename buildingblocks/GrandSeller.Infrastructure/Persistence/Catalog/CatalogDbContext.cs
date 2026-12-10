using GrandSeller.Core.Modules.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace GrandSeller.Infrastructure.Persistence.Catalog;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<MarketListing> MarketListings => Set<MarketListing>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasDefaultSchema("catalog");
        b.ApplyConfigurationsFromAssembly(typeof(ProductConfig).Assembly);
    }
}