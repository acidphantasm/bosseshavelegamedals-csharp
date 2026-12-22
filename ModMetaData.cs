namespace BossesHaveLegaMedals;

using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Web;

public record ModMetadata : IModMetadata, IModBlazorMetadata
{
    public string ModGuid { get; init; } = "com.acidphantasm.bosseshavelegamedals";
    public string Name { get; init; } = "Bosses Have Lega Medals";
    public string Author { get; init; } = "acidphantasm";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("3.0.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~5.0.0");
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public bool HasPrepatcher { get; init; }
    public string? WWWRootUrl { get; init; }
    public string? HomePage { get; init; } = "/bosseshavelegamedals";
    public string? HomePageDescription { get; init; } = "Configure the Lega Medal drop chance for bosses.";
    public string License { get; init; } = "MIT";
}