using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.Core.Pipeline;

/// <summary>Checks structural pipeline invariants before any operation is scheduled.</summary>
public static class PipelineRequestValidator
{
    public static void Validate(BuildRequest request, string currentAdapterVersion)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateOperation(request.Operation, GameOperation.Build, currentAdapterVersion);
        ArgumentNullException.ThrowIfNull(request.Input);

        var hasRevision = !string.IsNullOrWhiteSpace(request.Input.SourceRevision);
        var hasManifestHash = !string.IsNullOrWhiteSpace(request.Input.SourceManifestSha256);
        if (hasRevision == hasManifestHash)
            throw new ArgumentException("Specify exactly one source revision or manifest SHA-256.", nameof(request));

        if (hasManifestHash)
            ValidateDigest(request.Input.SourceManifestSha256!, "source manifest");
    }

    public static void Validate(TestRequest request, string currentAdapterVersion)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateOperation(request.Operation, GameOperation.Test, currentAdapterVersion);
        ValidateArtifact(request.BuildArtifact, nameof(request.BuildArtifact));
        ArgumentException.ThrowIfNullOrWhiteSpace(request.TestProfile);
    }

    public static void Validate(InstallRequest request, string currentAdapterVersion)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateOperation(request.Operation, GameOperation.Install, currentAdapterVersion);
        ValidateArtifact(request.Package, nameof(request.Package));
        if (request.InstallationProfileId == Guid.Empty)
            throw new ArgumentException("An installation profile is required.", nameof(request));
        if (request.ApprovalId == Guid.Empty)
            throw new ArgumentException("An approval reference is required.", nameof(request));
        ValidateDigest(request.ChangePlanDigest, "change plan");
    }

    public static void Validate(PipelineResult result, Guid expectedOperationId)
    {
        ArgumentNullException.ThrowIfNull(result);
        if (expectedOperationId == Guid.Empty || result.OperationId != expectedOperationId)
            throw new ArgumentException("The result must identify the scheduled operation.", nameof(result));
        if (!Enum.IsDefined(result.Status))
            throw new ArgumentException("The result contains an unknown terminal status.", nameof(result));
        ArgumentNullException.ThrowIfNull(result.Diagnostics);
        ArgumentNullException.ThrowIfNull(result.Artifacts);
        if (result.Diagnostics.Any(diagnostic => diagnostic is null
            || !Enum.IsDefined(diagnostic.Severity)
            || string.IsNullOrWhiteSpace(diagnostic.Code)
            || string.IsNullOrWhiteSpace(diagnostic.SafeMessage)))
            throw new ArgumentException("The result contains an invalid diagnostic.", nameof(result));
        if (result.Status == PipelineStatus.Succeeded
            && result.Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error))
            throw new ArgumentException("A successful result cannot contain error diagnostics.", nameof(result));
        foreach (var artifact in result.Artifacts)
            ValidateArtifact(artifact, nameof(result.Artifacts));
    }

    private static void ValidateOperation(
        PipelineOperationContext? operation, GameOperation stage, string currentAdapterVersion)
    {
        ArgumentNullException.ThrowIfNull(operation);
        if (operation.OperationId == Guid.Empty || operation.ProjectId == Guid.Empty || operation.WorkspaceId == Guid.Empty)
            throw new ArgumentException("An operation, project, and workspace ID are required.", nameof(operation));
        if (operation.RunId == Guid.Empty)
            throw new ArgumentException("A provided run ID cannot be empty.", nameof(operation));
        ArgumentNullException.ThrowIfNull(operation.Target);
        ArgumentNullException.ThrowIfNull(operation.CapabilityEvidence);
        var evidence = operation.CapabilityEvidence;
        if (!operation.CapabilityEvidence.IsVerifiedFor(operation.Target, stage, currentAdapterVersion)
            || evidence.Diagnostics is null
            || evidence.Diagnostics.Any(diagnostic => diagnostic is null || diagnostic.Severity == DiagnosticSeverity.Error))
            throw new ArgumentException($"Current Verified capability evidence for {stage} is required.", nameof(operation));
    }

    private static void ValidateArtifact(ArtifactRef? artifact, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(artifact, parameterName);
        if (artifact.Id == Guid.Empty)
            throw new ArgumentException("An artifact ID is required.", parameterName);
        ArgumentException.ThrowIfNullOrWhiteSpace(artifact.Kind);
        if (artifact.SizeBytes < 0)
            throw new ArgumentOutOfRangeException(parameterName, "Artifact size cannot be negative.");
        var path = artifact.WorkspaceRelativePath;
        if (string.IsNullOrWhiteSpace(path) || path.Contains('\\') || path.Contains(':') || path.StartsWith('/')
            || path.Split('/').Any(segment => segment.Length == 0 || segment is "." or ".."))
            throw new ArgumentException("Artifact path must be a normalized workspace-relative path.", parameterName);
        ValidateDigest(artifact.Sha256, "artifact");
    }

    private static void ValidateDigest(string value, string label)
    {
        if (string.IsNullOrWhiteSpace(value)
            || value.Length != 64
            || !value.All(char.IsAsciiHexDigit)
            || value.Any(char.IsAsciiLetterUpper))
            throw new ArgumentException($"The {label} hash must be lowercase SHA-256 hexadecimal.", label);
    }
}
