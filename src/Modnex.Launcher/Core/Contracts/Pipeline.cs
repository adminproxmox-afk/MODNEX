using System.Collections.Immutable;

namespace Modnex.Launcher.Core.Contracts;

public enum PipelineStatus { Succeeded = 1, Failed, Cancelled, Denied, Unsupported }
public enum RollbackState { NotNeeded, Available, Restored, Failed, Unavailable }

public sealed record ArtifactRef
{
    public Guid ArtifactId { get; }
    public string Kind { get; }
    public string RelativePath { get; }
    public string Sha256 { get; }

    public ArtifactRef(Guid artifactId, string kind, string relativePath, string sha256)
    {
        if (artifactId == Guid.Empty)
            throw new ArgumentException("Expected an artifact ID.", nameof(artifactId));
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        if (relativePath.Contains(':') || relativePath.Split('/', '\\').Any(part => part is "" or "." or ".."))
            throw new ArgumentException("Expected a workspace-relative artifact path.", nameof(relativePath));

        ArtifactId = artifactId;
        Kind = kind;
        RelativePath = relativePath;
        Sha256 = ContractHash.Normalize(sha256);
    }
}

/// <summary>Store the attempt separately from its result. A retry with changed inputs needs a new operation ID.</summary>
public sealed record PipelineOperation(
    OperationScope Scope, GameCapabilities Capability, DateTimeOffset StartedAtUtc, DateTimeOffset? FinishedAtUtc = null)
{
    internal PipelineOperation RequireStage(GameOperation stage)
    {
        ArgumentNullException.ThrowIfNull(Scope);
        ArgumentNullException.ThrowIfNull(Capability);
        if (Capability.Operation != stage)
            throw new ArgumentException($"Expected {stage} capability evidence.", nameof(Capability));
        return this;
    }
}

public sealed record ModBuildRequest(PipelineOperation Operation, string SourceRevision)
{
    public PipelineOperation Operation { get; } = Operation.RequireStage(GameOperation.Build);
}

public sealed record ModTestRequest(PipelineOperation Operation, ArtifactRef Package, string TestProfile)
{
    public PipelineOperation Operation { get; } = Operation.RequireStage(GameOperation.Test);
}

public sealed record ModInstallRequest(
    PipelineOperation Operation, ArtifactRef Package, Guid InstallationId, string ChangePlanHash, Guid ApprovalId)
{
    public PipelineOperation Operation { get; } = Operation.RequireStage(GameOperation.Install);
    public string ChangePlanHash { get; } = ContractHash.Normalize(ChangePlanHash);
}

public sealed record PipelineResult(
    Guid OperationId,
    PipelineStatus Status,
    ImmutableArray<Diagnostic> Diagnostics,
    ImmutableArray<ArtifactRef> Artifacts);

public sealed record TestSummary(int Passed, int Failed, int Skipped, Guid? ReportArtifactId);
public sealed record TestResult(PipelineResult Result, TestSummary? Summary);

public sealed record InstallationEvidence(Guid InstallationId, ArtifactRef Package, Guid ChangeManifestId, bool Verified);
public sealed record RollbackInfo(RollbackState State, Guid? UndoManifestId, ImmutableArray<Diagnostic> Diagnostics);
public sealed record InstallResult(PipelineResult Result, InstallationEvidence? Installation, RollbackInfo? Rollback);

public interface IModBuilder
{
    Task<PipelineResult> BuildAsync(ModBuildRequest request, CancellationToken cancellationToken);
}

public interface IModTester
{
    Task<TestResult> TestAsync(ModTestRequest request, CancellationToken cancellationToken);
}

public interface IModInstaller
{
    Task<InstallResult> InstallAsync(ModInstallRequest request, CancellationToken cancellationToken);
}
