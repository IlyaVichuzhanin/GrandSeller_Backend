// services/worker/Jobs/SyncOzonProductsJob.cs
using GrandSeller.Core.Modules.Catalog.Domain;
using GrandSeller.Infrastructure.Marketplaces.Ozon;
using GrandSeller.Infrastructure.Persistence.Catalog;
using Microsoft.EntityFrameworkCore;
using GrandSeller.Core.Common;

public sealed class SyncOzonProductsJob(CatalogDbContext db, IOzonClient ozon, ILogger<SyncOzonProductsJob> log)
{
    public async Task ExecuteAsync(Guid storeId, CancellationToken ct)
    {
        var remote = await ozon.ListProductsAsync(storeId, ct);
        log.LogInformation("Fetched {Count} products from Ozon for store {Store}", remote.Count, storeId);

        foreach (var r in remote)
        {
            // Upsert по (marketplace, store, offer_id)
            var listing = await db.MarketListings
                .FirstOrDefaultAsync(l => l.Marketplace == MarketplaceKind.Ozon
                                       && l.StoreId == storeId
                                       && l.ExternalOfferId == r.OfferId, ct);

            if (listing is null)
            {
                // Новый листинг: создаём Product с заглушкой, если его нет
                var product = await db.Products
                    .FirstOrDefaultAsync(p => p.Sku == r.OfferId, ct)
                    ?? new Product { Sku = r.OfferId, Name = r.Name ?? r.OfferId };

                listing = new MarketListing
                {
                    Product = product,
                    StoreId = storeId,
                    Marketplace = MarketplaceKind.Ozon,
                    ExternalOfferId = r.OfferId,
                    ExternalSku = r.Sku,
                    ExternalBarcode = r.Barcode,
                    IsActive = r.Visible
                };
                db.MarketListings.Add(listing);
            }
            else
            {
                listing.ExternalSku = r.Sku;
                listing.ExternalBarcode = r.Barcode;
                listing.IsActive = r.Visible;
                listing.LastSyncedAt = DateTimeOffset.UtcNow;
            }
        }

        await db.SaveChangesAsync(ct);
    }
}