using System.Collections.Immutable;

namespace Modnex.Launcher.Core.Contracts;

public enum LoaderState { Unspecified, NotApplicable, Selected }
public enum GameOperation { Build = 1, Test = 2, Install = 3 }
public enum CapabilitySupportState { Unknown, Planned, Partial, Verified, Unsupported }
public enum DiagnosticSeverity { Info, Warning, Error }
public enum DiscoveryStatus { Found, NotFound, Unsupported, AccessDenied, InvalidLayout, Cancelled, Failed }

public sealed record LoaderSelection
{
    public LoaderState State { get; }
    public string? Key { get; }
    public string? Version { get; }

    public LoaderSelection(LoaderState state, string? key = null, string? version = null)
    {
        if (!Enum.IsDefined(state))
            throw new ArgumentOutOfRangeException(nameof(state));

        if (state == LoaderState.Selected)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key);
            if (key.Any(char.IsWhiteSpace) || key.Equals("none", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Expected a loader identifier.", nameof(key));
            if (version is not null)
                ArgumentException.ThrowIfNullOrWhiteSpace(version);
        }
        else if (key is not null || version is not null)
        {
            throw new ArgumentException("Only a selected loader can have a key or version.");
        }

        State = state;
        Key = key;
        Version = version;
    }
}

public sealed record GameTarget
{
    public string GameKey { get; }
    public string? Edition { get; }
    public string? GameVersion { get; }
    public LoaderSelection Loader { get; }

    public GameTarget(string gameKey, string? edition = null, string? gameVersion = null, LoaderSelection? loader = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gameKey);
        if (edition is not null)
            ArgumentException.ThrowIfNullOrWhiteSpace(edition);
        if (gameVersion is not null)
            ArgumentException.ThrowIfNullOrWhiteSpace(gameVersion);

        GameKey = gameKey;
        Edition = edition;
        GameVersion = gameVersion;
        Loader = loader ?? new LoaderSelection(LoaderState.Unspecified);
    }
}

public sealed record GameMetadata(string Key, string Name, CapabilitySupportState SupportStatus);

public sealed record Diagnostic(
    string Code, DiagnosticSeverity Severity, string Message,
    string? RelativePath = null, int? Line = null, int? Column = null);

public sealed record GameCapabilities(
    GameTarget Target,
    GameOperation Operation,
    CapabilitySupportState Support,
    string AdapterVersion,
    int CapabilitySchemaVersion,
    DateTimeOffset CheckedAtUtc,
    ImmutableArray<string> Limitations,
    ImmutableArray<Diagnostic> Diagnostics)
{
    public const int CurrentSchemaVersion = 1;

    // The adapter verifies edition and loader applicability for this exact target.
    public bool IsVerifiedFor(GameTarget target, GameOperation operation, string currentAdapterVersion) =>
        Support == CapabilitySupportState.Verified &&
        Target == target && Operation == operation && Enum.IsDefined(operation) &&
        target.GameVersion is not null && target.Loader.State != LoaderState.Unspecified &&
        !string.IsNullOrWhiteSpace(currentAdapterVersion) && AdapterVersion == currentAdapterVersion &&
        CapabilitySchemaVersion == CurrentSchemaVersion;
}

public sealed record InstallationCandidate(
    Guid InstallationId, string DisplayName, GameTarget ObservedTarget, string EvidenceSource, DateTimeOffset DetectedAtUtc);

public sealed record DiscoveryResult(
    DiscoveryStatus Status, ImmutableArray<InstallationCandidate> Candidates, ImmutableArray<Diagnostic> Diagnostics);

/// <summary>Local access service scoped to a single folder selection for one discovery request.</summary>
public interface IReadOnlyGameFolder
{
    Task<ImmutableArray<byte>> ReadMetadataAsync(string relativePath, CancellationToken cancellationToken);
}

public interface IGameAdapter
{
    string GameKey { get; }
    string AdapterVersion { get; }

    Task<GameCapabilities> GetCapabilitiesAsync(
        GameTarget target, GameOperation operation, CancellationToken cancellationToken);

    Task<DiscoveryResult> DetectInstallationAsync(
        IReadOnlyGameFolder folder, GameTarget? expectedTarget, CancellationToken cancellationToken);
}

public sealed record AssetDescriptor(string RelativePath, string Kind, string? ContentHash);

public interface IAssetCatalog
{
    Task<IReadOnlyList<AssetDescriptor>> ListAsync(Guid projectId, CancellationToken cancellationToken);
}
