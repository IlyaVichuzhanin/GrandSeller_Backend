namespace GrandSeller.Infrastructure.Marketplaces.Ozon;

public sealed class OzonListRequest
{
    public OzonListFilter Filter { get; set; } = new();
    public string LastId { get; set; } = "";
    public int Limit { get; set; } = 1000;
}

public sealed class OzonListFilter { public string Visibility { get; set; } = "ALL"; }

public sealed class OzonListResponse { public OzonListResult? Result { get; set; } }

public sealed class OzonListResult
{
    public List<OzonListItem> Items { get; set; } = [];
    public int TotalItems { get; set; }     // result.total отключён 07.12.2026
    public string LastId { get; set; } = "";
}

public sealed class OzonListItem
{
    public long ProductId { get; set; }
    public string OfferId { get; set; } = "";
    public long Sku { get; set; }
    public bool Archived { get; set; }
}

public sealed class OzonInfoListRequest
{
    public List<string> OfferId { get; set; } = [];
    public List<string>? ProductId { get; set; }
    public List<string>? Sku { get; set; }
}

public sealed class OzonInfoListResponse { public List<OzonProductInfo> Items { get; set; } = []; }

public sealed class OzonProductInfo
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public long Sku { get; set; }
    public string OfferId { get; set; } = "";
    public string Name { get; set; } = "";

    public string? Barcode { get; set; }
    public List<string> Barcodes { get; set; } = [];

    public int Depth { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public string? DimensionUnit { get; set; }
    public int Weight { get; set; }
    public string? WeightUnit { get; set; }
    public decimal VolumeWeight { get; set; }

    public bool IsKgt { get; set; }
    public bool IsArchived { get; set; }
    public bool IsAutoarchived { get; set; }
    public bool IsSuper { get; set; }
    public bool IsDiscounted { get; set; }

    public long DescriptionCategoryId { get; set; }
    public long TypeId { get; set; }
    public OzonModelInfo? ModelInfo { get; set; }

    public OzonStatuses? Statuses { get; set; }
    public OzonVisibilityDetails? VisibilityDetails { get; set; }
    public List<OzonSource> Sources { get; set; } = [];
    public List<OzonError> Errors { get; set; } = [];

    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}

public sealed class OzonModelInfo
{
    public long ModelId { get; set; }
    public int Count { get; set; }
}

public sealed class OzonStatuses
{
    public bool IsCreated { get; set; }
    public string? Status { get; set; }
    public string? ModerateStatus { get; set; }
    public string? ValidationStatus { get; set; }
    public string? StatusFailed { get; set; }
    public string? StatusDescription { get; set; }
    public DateTimeOffset? StatusUpdatedAt { get; set; }
}

public sealed class OzonVisibilityDetails
{
    public bool HasPrice { get; set; }
    public bool HasStock { get; set; }
}

public sealed class OzonSource
{
    public long Sku { get; set; }
    public string? ShipmentType { get; set; }
    public string? Source { get; set; }
    public string? QuantCode { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
}

public sealed class OzonError
{
    public string? Code { get; set; }
    public string? Message { get; set; }
    public string? Field { get; set; }
    public string? Level { get; set; }
}