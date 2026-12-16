namespace Modnex.Launcher.Core.Contracts;

public sealed record GameMetadata(string Key, string Name, string? Description);

public enum GameOperation { Build, Test, Install }
public enum CapabilitySupportState { Unknown, Planned, Partial, Verified, Unsupported }
public enum DiagnosticSeverity { Info, Warning, Error }

public sealed record Diagnostic(
    string Code,
    DiagnosticSeverity Severity,
    string SafeMessage,
    string? WorkspaceRelativePath = null,
    int? Line = null,
    int? Column = null,
    string? SuggestedAction = null);

/// <summary>Capability evidence is valid only for this exact target, operation, adapter and schema version.</summary>
public sealed record GameCapabilities(
    Guid ReportId,
    GameTarget Target,
    GameOperation Operation,
    CapabilitySupportState Support,
    string AdapterVersion,
    string CapabilitySchemaVersion,
    DateTimeOffset CheckedAtUtc,
    IReadOnlyList<string> Limitations,
    IReadOnlyList<Diagnostic> Diagnostics)
{
    public const string CurrentSchemaVersion = "1";

    public bool IsVerifiedFor(GameTarget target, GameOperation operation, string currentAdapterVersion) =>
        ReportId != Guid.Empty
        && Support == CapabilitySupportState.Verified
        && Target == target
        && IsExecutableTarget(target)
        && Operation == operation
        && Enum.IsDefined(operation)
        && !string.IsNullOrWhiteSpace(currentAdapterVersion)
        && string.Equals(AdapterVersion, currentAdapterVersion, StringComparison.Ordinal)
        && string.Equals(CapabilitySchemaVersion, CurrentSchemaVersion, StringComparison.Ordinal)
        && CheckedAtUtc != default
        && CheckedAtUtc.Offset == TimeSpan.Zero;

    private static bool IsExecutableTarget(GameTarget target) =>
        !string.IsNullOrWhiteSpace(target.GameKey)
        && !string.IsNullOrWhiteSpace(target.Edition)
        && !string.IsNullOrWhiteSpace(target.GameVersion)
        && target.Loader is not null
        && target.Loader.State != LoaderState.Unspecified
        && (target.Loader.State == LoaderState.NotApplicable
            || target.Loader.State == LoaderState.Selected && !string.IsNullOrWhiteSpace(target.Loader.Key));
}

public interface IReadOnlyDirectoryScope
{
    string DisplayName { get; }
    Task<IReadOnlyList<string>> EnumerateFilesAsync(string relativeDirectory, CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string relativePath, CancellationToken cancellationToken);
}

public sealed record GameDiscoveryRequest(IReadOnlyDirectoryScope SelectedFolder, GameTarget? ExpectedTarget);
public enum GameDiscoveryOutcome { Found, NotFound, Unsupported, AccessDenied, InvalidLayout, Cancelled, Failed }
public sealed record InstallationCandidate(Guid InstallationId, string DisplayName, GameTarget? ObservedTarget, string EvidenceSource, DateTimeOffset DetectedAtUtc);
public sealed record GameDiscoveryResult(GameDiscoveryOutcome Outcome, IReadOnlyList<InstallationCandidate> Candidates, IReadOnlyList<Diagnostic> Diagnostics);

public interface IGameAdapter
{
    string GameKey { get; }
    string AdapterVersion { get; }
    Task<GameCapabilities> GetCapabilitiesAsync(GameTarget target, GameOperation operation, CancellationToken cancellationToken);
}

/// <summary>Optional adapter capability. Implementations receive only a scoped, read-only folder interface.</summary>
public interface IGameInstallationDiscovery
{
    Task<GameDiscoveryResult> DiscoverInstallationsAsync(GameDiscoveryRequest request, CancellationToken cancellationToken);
}

public sealed record PipelineOperationContext(
    Guid OperationId,
    Guid ProjectId,
    Guid? RunId,
    Guid WorkspaceId,
    GameTarget Target,
    GameCapabilities CapabilityEvidence);

/// <summary>Exactly one source reference must be supplied and validated by the pipeline service.</summary>
public sealed record BuildInput(string? SourceRevision, string? SourceManifestSha256);
public sealed record BuildRequest(PipelineOperationContext Operation, BuildInput Input);
public sealed record TestRequest(PipelineOperationContext Operation, ArtifactRef BuildArtifact, string TestProfile);
public sealed record InstallRequest(
    PipelineOperationContext Operation,
    ArtifactRef Package,
    Guid InstallationProfileId,
    string ChangePlanDigest,
    Guid ApprovalId);

public enum PipelineStatus { Succeeded, Failed, Cancelled, Denied, Unsupported }
public sealed record ArtifactRef(Guid Id, string Kind, string WorkspaceRelativePath, string Sha256, long SizeBytes);
public sealed record PipelineResult(Guid OperationId, PipelineStatus Status, IReadOnlyList<Diagnostic> Diagnostics, IReadOnlyList<ArtifactRef> Artifacts);
public sealed record TestSummary(int Passed, int Failed, int Skipped, ArtifactRef? Report);
public sealed record TestResult(PipelineResult Result, TestSummary? Summary);

public enum InstallationVerification { Verified, Unverified, Failed }
public sealed record InstallationEvidence(
    Guid InstallationProfileId,
    Guid ArtifactId,
    string ArtifactSha256,
    string ChangeManifestReference,
    InstallationVerification Verification);

public enum RollbackState { NotNeeded, Available, Restored, Failed, Unavailable }
public sealed record RollbackInfo(
    RollbackState State,
    Guid? UndoManifestId,
    IReadOnlyList<string> AffectedInstallationRelativePaths,
    Guid? RecoveryOperationId,
    IReadOnlyList<Diagnostic> Diagnostics);

public sealed record InstallResult(PipelineResult Result, InstallationEvidence? Installation, RollbackInfo? Rollback);

public interface IModBuilder { Task<PipelineResult> BuildAsync(BuildRequest request, CancellationToken cancellationToken); }
public interface IModTester { Task<TestResult> TestAsync(TestRequest request, CancellationToken cancellationToken); }
public interface IModInstaller { Task<InstallResult> InstallAsync(InstallRequest request, CancellationToken cancellationToken); }

/// <summary>Inventory only; source/license provenance is deferred to the asset pipeline milestone.</summary>
public sealed record AssetDescriptor(string RelativePath, string Kind, string? ContentHash);
public interface IAssetCatalog { Task<IReadOnlyList<AssetDescriptor>> ListAsync(Guid projectId, CancellationToken cancellationToken); }
