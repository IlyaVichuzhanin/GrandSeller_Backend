using GrandSeller.Core.Common;
using GrandSeller.Core.Modules.Catalog.Domain;
using GrandSeller.Core.Modules.Catalog.Public;
using Microsoft.EntityFrameworkCore;

namespace GrandSeller.Infrastructure.Persistence.Catalog;

public sealed class CatalogService(CatalogDbContext db) : ICatalogApi
{
    public async Task<ProductPackingDto?> GetPackingAsync(Guid productId, CancellationToken ct = default)
    {
        var p = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == productId, ct);
        return p is null ? null
            : new ProductPackingDto(p.LengthMm, p.WidthMm, p.HeightMm, p.WeightG, p.Sku);
    }

    public async Task<IReadOnlyList<(Guid ProductId, string ExternalSku)>> ResolveByExternalSkuAsync(
        Guid storeId, MarketplaceKind marketplace, IReadOnlyList<string> externalSkus,
        CancellationToken ct = default)
    {
        var set = externalSkus.ToHashSet();
        var rows = await db.MarketListings.AsNoTracking()
            .Where(l => l.StoreId == storeId
                        && l.Marketplace == marketplace
                        && l.ExternalSku != null
                        && set.Contains(l.ExternalSku)
                        && l.IsActive)
            .Select(l => new { l.ProductId, l.ExternalSku })
            .ToListAsync(ct);

        return rows.Select(r => (r.ProductId, r.ExternalSku!)).ToList();
    }
}