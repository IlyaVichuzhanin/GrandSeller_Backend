namespace GrandSeller.Core.Modules.Catalog.Domain;

public sealed class Product
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Sku { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Brand { get; set; }
    public string? Description { get; set; }

    public int LengthMm { get; set; }
    public int WidthMm { get; set; }
    public int HeightMm { get; set; }
    public int WeightG { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<MarketListing> Listings { get; } = [];
    public List<ProductBarcode> Barcodes { get; } = [];
}