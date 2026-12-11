namespace GrandSeller.Infrastructure.Marketplaces.Ozon;

public sealed class OzonOptions
{
    public string BaseUrl { get; set; } = "https://api-seller.ozon.ru";
    public string ClientId { get; set; } = "";
    public string ApiKey { get; set; } = "";
    public Guid StoreId { get; set; }
    public int PageSize { get; set; } = 1000;
    public int BatchSize { get; set; } = 200;
    public int DelayMs { get; set; } = 250;
}