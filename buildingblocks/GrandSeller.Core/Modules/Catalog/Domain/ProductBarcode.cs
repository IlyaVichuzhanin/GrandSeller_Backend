namespace GrandSeller.Core.Modules.Catalog.Domain;

public sealed class ProductBarcode
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;

    public string Barcode { get; set; } = default!;
    public bool IsPrimary { get; set; }
    public string? Source { get; set; }          // ozon | wb | manual
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}