using System.Text.Json;
using GrandSeller.Core.Common;
using GrandSeller.Core.Modules.Catalog.Domain;
using GrandSeller.Infrastructure.Persistence.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GrandSeller.Infrastructure.Marketplaces.Ozon;

public sealed record OzonSyncResult(int Scanned, int Created, int Updated, int Pages, int ArchivedScanned);

public sealed class OzonProductSyncService(
    OzonClient client,
    CatalogDbContext db,
    OzonOptions opt,
    ILogger<OzonProductSyncService> log)
{
    public async Task<OzonSyncResult> RunAsync(CancellationToken ct)
    {
        // Проход 1: активные. visibility=ALL у Ozon = "все, кроме архивных".
        var active = await SyncPassAsync("ALL", forceArchived: false, ct);

        // Проход 2: архив. Создаём листинги для истории продаж и рентабельности.
        var archived = await SyncPassAsync("ARCHIVED", forceArchived: true, ct);

        var scanned = active.Scanned + archived.Scanned;
        var created = active.Created + archived.Created;
        var updated = active.Updated + archived.Updated;
        var pages = active.Pages + archived.Pages;

        log.LogInformation(
            "Ozon sync: scanned={Scanned} (active={Active}, archived={Archived}) created={Created} updated={Updated} pages={Pages}",
            scanned, active.Scanned, archived.Scanned, created, updated, pages);

        return new OzonSyncResult(scanned, created, updated, pages, archived.Scanned);
    }

    private async Task<(int Scanned, int Created, int Updated, int Pages)> SyncPassAsync(
        string visibility, bool forceArchived, CancellationToken ct)
    {
        int scanned = 0, created = 0, updated = 0, pages = 0;
        var lastId = "";

        do
        {
            var page = await client.GetProductListAsync(lastId, opt.PageSize, visibility, ct);
            pages++;
            if (page.Items.Count == 0) break;
            scanned += page.Items.Count;

            var archivedByOffer = page.Items.ToDictionary(x => x.OfferId, x => x.Archived);

            foreach (var batch in page.Items.Chunk(opt.BatchSize))
            {
                var infos = await client.GetProductInfoAsync(batch.Select(x => x.OfferId).ToList(), ct);

                foreach (var info in infos)
                {
                    var isNew = await UpsertAsync(info, archivedByOffer.GetValueOrDefault(info.OfferId), forceArchived, ct);
                    if (isNew) created++; else updated++;
                }

                await db.SaveChangesAsync(ct);
                await Task.Delay(opt.DelayMs, ct);
            }

            lastId = page.LastId;
        }
        while (!string.IsNullOrEmpty(lastId));

        return (scanned, created, updated, pages);
    }

    private async Task<bool> UpsertAsync(OzonProductInfo info, bool archivedFromList, bool forceArchived, CancellationToken ct)
    {
        var listing = await db.MarketListings
            .Include(l => l.Product).ThenInclude(p => p.Barcodes)
            .Include(l => l.Skus)
            .FirstOrDefaultAsync(l => l.Marketplace == MarketplaceKind.Ozon
                                   && l.StoreId == opt.StoreId
                                   && l.ExternalOfferId == info.OfferId, ct);

        var isNew = listing is null;
        if (listing is null)
        {
            var product = await db.Products.Include(p => p.Barcodes)
                .FirstOrDefaultAsync(p => p.Sku == info.OfferId, ct);

            if (product is null)
            {
                product = new Product { Sku = info.OfferId, Name = info.Name };
                db.Products.Add(product);
            }

            listing = new MarketListing
            {
                Product = product,
                StoreId = opt.StoreId,
                Marketplace = MarketplaceKind.Ozon,
                ExternalOfferId = info.OfferId
            };
            db.MarketListings.Add(listing);
        }

        var p = listing.Product;

        if (string.IsNullOrWhiteSpace(p.Name)) p.Name = info.Name;

        p.LengthMm = ToMm(info.Depth, info.DimensionUnit);
        p.WidthMm = ToMm(info.Width, info.DimensionUnit);
        p.HeightMm = ToMm(info.Height, info.DimensionUnit);
        p.WeightG = ToG(info.Weight, info.WeightUnit);
        p.UpdatedAt = DateTimeOffset.UtcNow;

        listing.ExternalProductId = info.ProductId != 0 ? info.ProductId : info.Id;
        listing.ExternalName = info.Name;
        listing.VolumeWeightKg = info.VolumeWeight;
        listing.IsKgt = info.IsKgt;
        listing.DescriptionCategoryId = info.DescriptionCategoryId;
        listing.TypeId = info.TypeId;
        listing.ModelId = info.ModelInfo?.ModelId ?? 0;
        listing.ModelCount = info.ModelInfo?.Count ?? 0;

        if (info.Statuses is { } st)
        {
            listing.IsCreated = st.IsCreated;
            listing.Status = st.Status;
            listing.ModerateStatus = st.ModerateStatus;
            listing.ValidationStatus = st.ValidationStatus;
            listing.StatusFailed = st.StatusFailed;
            listing.StatusDescription = st.StatusDescription;
            listing.StatusUpdatedAt = st.StatusUpdatedAt;
        }

        listing.HasPrice = info.VisibilityDetails?.HasPrice ?? false;
        listing.HasStock = info.VisibilityDetails?.HasStock ?? false;
        listing.IsSuper = info.IsSuper;
        listing.IsDiscounted = info.IsDiscounted;
        listing.IsAutoArchived = info.IsAutoarchived;

        // Архив = вердикт площадки ИЛИ признак прохода ARCHIVED
        listing.IsArchived = info.IsArchived || info.IsAutoarchived || archivedFromList || forceArchived;
        listing.IsActive = !listing.IsArchived;

        listing.ErrorsJson = info.Errors.Count > 0 ? JsonSerializer.Serialize(info.Errors) : null;
        listing.ExternalCreatedAt = info.CreatedAt;
        listing.ExternalUpdatedAt = info.UpdatedAt;
        listing.LastSyncedAt = DateTimeOffset.UtcNow;

        UpsertSkus(listing, info);
        UpsertBarcodes(p, info);

        listing.ExternalSku = listing.Skus.FirstOrDefault()?.Sku.ToString()
                              ?? (info.Sku > 0 ? info.Sku.ToString() : listing.ExternalSku);
        listing.ExternalBarcode = p.Barcodes.FirstOrDefault(b => b.IsPrimary)?.Barcode
                                  ?? info.Barcodes.FirstOrDefault() ?? info.Barcode;

        return isNew;
    }

    private void UpsertSkus(MarketListing listing, OzonProductInfo info)
    {
        var sources = info.Sources.Count > 0
            ? info.Sources
            : info.Sku > 0 ? [new OzonSource { Sku = info.Sku }] : [];

        foreach (var s in sources.Where(x => x.Sku > 0))
        {
            var row = listing.Skus.FirstOrDefault(x => x.Sku == s.Sku);
            if (row is null)
            {
                row = new ListingSku { Sku = s.Sku };
                listing.Skus.Add(row);
            }
            row.Scheme = NormalizeScheme(s.ShipmentType);
            row.Source = s.Source;
            row.QuantCode = s.QuantCode;
            row.ExternalCreatedAt = s.CreatedAt;
        }
    }

    private void UpsertBarcodes(Product product, OzonProductInfo info)
    {
        var codes = info.Barcodes.Where(b => !string.IsNullOrWhiteSpace(b)).ToList();
        if (codes.Count == 0 && !string.IsNullOrWhiteSpace(info.Barcode)) codes.Add(info.Barcode!);

        for (var i = 0; i < codes.Count; i++)
        {
            var row = product.Barcodes.FirstOrDefault(x => x.Barcode == codes[i]);
            if (row is null)
            {
                row = new ProductBarcode { Barcode = codes[i], Source = "ozon" };
                product.Barcodes.Add(row);
            }
            row.IsPrimary = i == 0;
        }
    }

    private static string NormalizeScheme(string? s)
    {
        var v = (s ?? "").ToUpperInvariant();
        if (v.Contains("RFBS")) return "RFBS";
        if (v.Contains("FBO")) return "FBO";
        if (v.Contains("FBS")) return "FBS";
        if (v.Contains("FBP")) return "FBP";
        return "UNKNOWN";
    }

    private static int ToMm(int v, string? unit) => unit == "cm" ? v * 10 : v;
    private static int ToG(int v, string? unit) => unit == "kg" ? v * 1000 : v;
}