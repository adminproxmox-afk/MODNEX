using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.AssetPipeline;

/// <summary>Session metadata only. Project IDs never resolve to folders.</summary>
public sealed class SessionAssetCatalog : IAssetCatalog
{
    private readonly Dictionary<Guid, AssetManifest> manifests = new();

    public static AssetManifest ReadSample()
    {
        using var stream = typeof(SessionAssetCatalog).Assembly.GetManifestResourceStream("sample.manifest.json")
            ?? throw new InvalidOperationException("Missing embedded sample manifest.");
        using var reader = new StreamReader(stream);
        return AssetManifest.Parse(reader.ReadToEnd());
    }

    public AssetManifest Get(Guid projectId) => manifests.GetValueOrDefault(projectId, AssetManifest.Empty);

    public void Set(Guid projectId, AssetManifest manifest)
    {
        if (projectId == Guid.Empty) throw new ArgumentException("Expected a project ID.", nameof(projectId));
        ArgumentNullException.ThrowIfNull(manifest);
        manifests[projectId] = manifest;
    }

    public Task<IReadOnlyList<AssetDescriptor>> ListAsync(Guid projectId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var assets = Get(projectId).Assets;
        return Task.FromResult<IReadOnlyList<AssetDescriptor>>(assets.Select(entry =>
            new AssetDescriptor(entry.RelativePath, entry.Kind.ToString(), entry.GetContentHash())).ToArray());
    }
}
