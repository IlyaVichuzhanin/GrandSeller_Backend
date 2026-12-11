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
    public long ExternalProductId { get; set; }
    public string? ExternalSku { get; set; }        // основной SKU (для быстрых запросов)
    public string? ExternalBarcode { get; set; }
    public string? ExternalName { get; set; }

    // логистика (вердикт площадки)
    public decimal VolumeWeightKg { get; set; }
    public bool IsKgt { get; set; }

    // классификация площадки
    public long DescriptionCategoryId { get; set; }
    public long TypeId { get; set; }
    public long ModelId { get; set; }
    public int ModelCount { get; set; }

    // статусы
    public bool IsCreated { get; set; }
    public string? Status { get; set; }
    public string? ModerateStatus { get; set; }
    public string? ValidationStatus { get; set; }
    public string? StatusFailed { get; set; }
    public string? StatusDescription { get; set; }
    public DateTimeOffset? StatusUpdatedAt { get; set; }

    // видимость и флаги
    public bool HasPrice { get; set; }
    public bool HasStock { get; set; }
    public bool IsArchived { get; set; }
    public bool IsAutoArchived { get; set; }
    public bool IsSuper { get; set; }
    public bool IsDiscounted { get; set; }
    public bool IsActive { get; set; } = true;

    public string? ErrorsJson { get; set; }

    public DateTimeOffset? ExternalCreatedAt { get; set; }
    public DateTimeOffset? ExternalUpdatedAt { get; set; }
    public DateTimeOffset LastSyncedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<ListingSku> Skus { get; } = [];
}