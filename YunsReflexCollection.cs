using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Common.Models.Logging;

namespace ReturnYRC;

// SPT 4.1 replaced the AbstractModMetadata base class with a plain IModMetadata
// interface, and dropped IsBundleMod (bundle mods are picked up from bundles.json).
public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.glassfullofslop.yunsreflexcollection";
    public string Name { get; init; } = "YunsReflexCollection";
    public string Author { get; init; } = "GlassFullOfSlop";
    public List<string>? Contributors { get; init; }
    public SemanticVersioning.Version Version { get; init; } = new("1.0.3");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}

// OnLoadOrder.PostSptModLoader became PostLoad, and IOnLoad.OnLoad() became
// OnLoadAsync(CancellationToken).
[Injectable(TypePriority = OnLoadOrder.PostLoad)]
public class ReturnYRC(ISptLogger<ReturnYRC> logger) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        logger.Success("Yun's Reflex Collection Loaded!");
        return Task.CompletedTask;
    }
}
