namespace Modnex.Launcher.Core.Contracts;

public sealed record GameMetadata(string Key, string Name, string? Edition, string? Version, string SupportStatus);
public sealed record GameCapabilities(string GameKey, string? Version, IReadOnlyList<string> SupportedFeatures, IReadOnlyList<string> Limitations);
public sealed record ModBuildRequest(Guid ProjectId, string WorkspacePath, string? GameVersion, string? ModLoader);
public sealed record PipelineResult(bool Succeeded, string Summary, IReadOnlyList<string> Artifacts, IReadOnlyList<string> Diagnostics);

public interface IGameAdapter
{
    string GameKey { get; }
    Task<GameCapabilities> GetCapabilitiesAsync(string? version, CancellationToken cancellationToken);
    Task<string?> DetectInstallationAsync(CancellationToken cancellationToken);
}

public interface IModBuilder { Task<PipelineResult> BuildAsync(ModBuildRequest request, CancellationToken cancellationToken); }
public interface IModTester { Task<PipelineResult> TestAsync(ModBuildRequest request, CancellationToken cancellationToken); }
public interface IModInstaller { Task<PipelineResult> InstallAsync(ModBuildRequest request, CancellationToken cancellationToken); }

public sealed record AssetDescriptor(string RelativePath, string Kind, string? ContentHash);
public interface IAssetCatalog { Task<IReadOnlyList<AssetDescriptor>> ListAsync(Guid projectId, CancellationToken cancellationToken); }
