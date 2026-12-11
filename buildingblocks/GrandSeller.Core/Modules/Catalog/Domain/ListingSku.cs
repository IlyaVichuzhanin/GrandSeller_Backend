namespace GrandSeller.Core.Modules.Catalog.Domain;

/// SKU листинга в разрезе схемы работы: у FBO и FBS они разные.
public sealed class ListingSku
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ListingId { get; set; }
    public MarketListing Listing { get; set; } = default!;

    public long Sku { get; set; }
    public string Scheme { get; set; } = "UNKNOWN";   // FBO | FBS | RFBS | FBP | UNKNOWN
    public string? Source { get; set; }
    public string? QuantCode { get; set; }
    public DateTimeOffset? ExternalCreatedAt { get; set; }
}