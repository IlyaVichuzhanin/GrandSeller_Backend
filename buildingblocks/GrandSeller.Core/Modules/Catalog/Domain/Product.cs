namespace GrandSeller.Core.Modules.Catalog.Domain;

public sealed class Product
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// Внутренний артикул селлера. Уникален в рамках системы.
    public string Sku { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string? Brand { get; set; }

    public string? Description { get; set; }

    // Габариты в миллиметрах, вес в граммах.
    // Нужны Shipments для расчёта грузомест и кластеров.
    public int LengthMm { get; set; }
    public int WidthMm { get; set; }
    public int HeightMm { get; set; }
    public int WeightG { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Оптимистичная блокировка: если два синка одновременно меняют товар,
    // второй упадёт с DbUpdateConcurrencyException → повторим.
    public byte[] RowVersion { get; set; } = default!;

    // Навигация
    public List<MarketListing> Listings { get; } = [];
}