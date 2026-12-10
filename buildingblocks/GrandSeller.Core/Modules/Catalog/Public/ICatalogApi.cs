using GrandSeller.Core.Common;

namespace GrandSeller.Core.Modules.Catalog.Public;

public record ProductPackingDto(int LengthMm, int WidthMm, int HeightMm, int WeightG, string Sku);

public interface ICatalogApi
{
    Task<ProductPackingDto?> GetPackingAsync(Guid productId, CancellationToken ct = default);

    Task<IReadOnlyList<(Guid ProductId, string ExternalSku)>> ResolveByExternalSkuAsync(
        Guid storeId, MarketplaceKind marketplace, IReadOnlyList<string> externalSkus,
        CancellationToken ct = default);
}