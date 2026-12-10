using GrandSeller.Core.Common;

namespace GrandSeller.Core.Modules.Catalog.Domain;

public sealed class MarketListing
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;

    public Guid StoreId { get; set; }

    public MarketplaceKind Marketplace { get; set; }

    public string ExternalOfferId { get; set; } = default!;
    public string? ExternalSku { get; set; }
    public string? ExternalBarcode { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTimeOffset LastSyncedAt { get; set; } = DateTimeOffset.UtcNow;
}