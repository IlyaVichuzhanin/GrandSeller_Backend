using GrandSeller.Infrastructure.Marketplaces.Ozon;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GrandSeller.Infrastructure;

public static class OzonModuleExtensions
{
    public static IServiceCollection AddOzonIntegration(this IServiceCollection s, IConfiguration cfg)
    {
        var opt = cfg.GetSection("Ozon").Get<OzonOptions>() ?? new OzonOptions();
        if (string.IsNullOrWhiteSpace(opt.ApiKey))
            throw new InvalidOperationException("Ozon:ApiKey не задан (проверь .env в корне репо)");

        s.AddSingleton(opt);

        s.AddHttpClient<OzonClient>(c =>
            {
                c.BaseAddress = new Uri(opt.BaseUrl);
                c.DefaultRequestHeaders.Add("Client-Id", opt.ClientId);
                c.DefaultRequestHeaders.Add("Api-Key", opt.ApiKey);
                c.Timeout = TimeSpan.FromSeconds(60);
            })
            .AddStandardResilienceHandler();   // retry/timeout/circuit breaker (429 в т.ч.)

        s.AddScoped<OzonProductSyncService>();
        return s;
    }
}