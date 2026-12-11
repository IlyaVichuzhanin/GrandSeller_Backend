using Microsoft.Extensions.Configuration;

namespace GrandSeller.Infrastructure.Common;

public static class EnvFile
{
    public static IConfigurationBuilder AddEnvFileFromRepoRoot(this IConfigurationBuilder cfg)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var path = Path.Combine(dir.FullName, ".env");
            if (File.Exists(path))
            {
                var dict = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
                foreach (var raw in File.ReadAllLines(path))
                {
                    var line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith('#')) continue;
                    var i = line.IndexOf('=');
                    if (i <= 0) continue;
                    var key = line[..i].Trim().Replace("__", ":");
                    var val = line[(i + 1)..].Trim().Trim('"');
                    dict[key] = val;
                }
                return cfg.AddInMemoryCollection(dict);
            }
            dir = dir.Parent!;
        }
        return cfg;
    }
}