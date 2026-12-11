using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace GrandSeller.Infrastructure.Marketplaces.Ozon;

public sealed class OzonClient(HttpClient http, ILogger<OzonClient> log)
{
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task<OzonListResult> GetProductListAsync(string lastId, int limit, string visibility, CancellationToken ct)
    {
        var res = await PostAsync<OzonListRequest, OzonListResponse>(
            "/v3/product/list",
            new OzonListRequest
            {
                LastId = lastId,
                Limit = limit,
                Filter = new OzonListFilter { Visibility = visibility }
            },
            ct);
        return res.Result ?? new OzonListResult();
    }

    public async Task<List<OzonProductInfo>> GetProductInfoAsync(IReadOnlyList<string> offerIds, CancellationToken ct)
    {
        var res = await PostAsync<OzonInfoListRequest, OzonInfoListResponse>(
            "/v3/product/info/list", new OzonInfoListRequest { OfferId = offerIds.ToList() }, ct);
        return res.Items;
    }

    private async Task<TRes> PostAsync<TReq, TRes>(string path, TReq body, CancellationToken ct)
    {
        using var resp = await http.PostAsJsonAsync(path, body, Json, ct);
        var text = await resp.Content.ReadAsStringAsync(ct);

        if (!resp.IsSuccessStatusCode)
        {
            log.LogError("Ozon {Path} -> {Status}: {Body}", path, (int)resp.StatusCode, text);
            resp.EnsureSuccessStatusCode();
        }

        return JsonSerializer.Deserialize<TRes>(text, Json)
               ?? throw new InvalidOperationException($"Ozon {path}: пустой ответ");
    }
}