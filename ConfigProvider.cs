namespace BossesHaveLegaMedals;

using System.Reflection;
using System.Text.Json;
using SPTarkov.Server.Core.DI;

public class ConfigProvider(LegaMedalsModConfig config) : IOnDIConstruct
{
    private static readonly string ConfigPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? throw new InvalidOperationException(), "config.json");

    private readonly SemaphoreSlim _saveLock = new(1, 1);

    internal Action<double, bool>? SettingsSaved { get; set; }

    public async Task SaveAsync(double chance, bool includeFollowers)
    {
        await _saveLock.WaitAsync();
        try
        {
            var updatedConfig = new LegaMedalsModConfig { LegaMedalChance = chance, IncludeFollowers = includeFollowers };
            var temporaryPath = ConfigPath + ".tmp";
            try
            {
                await SaveConfigToDiskAsync(updatedConfig, temporaryPath, CancellationToken.None);
                File.Move(temporaryPath, ConfigPath, true);
                SettingsSaved?.Invoke(chance, includeFollowers);
                config.LegaMedalChance = chance;
                config.IncludeFollowers = includeFollowers;
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }
        finally
        {
            _saveLock.Release();
        }
    }

    public static async Task OnDIConstructAsync(IServiceCollection serviceCollection, CancellationToken ct)
    {
        LegaMedalsModConfig config = await LoadConfigFromDiskAsync(ct);
        serviceCollection.AddSingleton(config);
        serviceCollection.AddSingleton<ConfigProvider>();
    }

    private static async Task<LegaMedalsModConfig> LoadConfigFromDiskAsync(CancellationToken ct)
    {
        if (!File.Exists(ConfigPath))
        {
            var defaultConfig = new LegaMedalsModConfig();
            await SaveConfigToDiskAsync(defaultConfig, ConfigPath, ct);
            return defaultConfig;
        }

        await using FileStream stream = File.OpenRead(ConfigPath);
        var config = await JsonSerializer.DeserializeAsync<LegaMedalsModConfig>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);

        return config ?? new LegaMedalsModConfig();
    }

    private static async Task SaveConfigToDiskAsync(LegaMedalsModConfig config, string path, CancellationToken ct)
    {
        await using FileStream stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, config, new JsonSerializerOptions { WriteIndented = true }, ct);
    }
}
