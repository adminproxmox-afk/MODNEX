using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.Core.Pipeline;
using Xunit;

namespace Modnex.Launcher.Tests;

public sealed class PipelineContractTests
{
    private const string AdapterVersion = "fixture-1";
    private const string Digest = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
    private static readonly GameTarget Target = new(
        "minecraft", "java", "1.20.1", new LoaderSelection(LoaderState.Selected, "forge", "47.4.28"));

    [Fact]
    public void BuildRequiresOneValidSourceAndExactBuildEvidence()
    {
        var request = new BuildRequest(Operation(GameOperation.Build), new("revision-42", null));
        PipelineRequestValidator.Validate(request, AdapterVersion);

        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { Input = new(null, null) }, AdapterVersion));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { Input = new("revision-42", Digest) }, AdapterVersion));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { Input = new(null, Digest.ToUpperInvariant()) }, AdapterVersion));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { Operation = Operation(GameOperation.Test) }, AdapterVersion));
    }

    [Fact]
    public void TestRequiresProfileAndSafeArtifactReference()
    {
        var request = new TestRequest(Operation(GameOperation.Test), Artifact(), "client-smoke");
        PipelineRequestValidator.Validate(request, AdapterVersion);

        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { TestProfile = "  " }, AdapterVersion));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { BuildArtifact = Artifact() with { WorkspaceRelativePath = "../outside.jar" } }, AdapterVersion));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { BuildArtifact = Artifact() with { Sha256 = "not-a-hash" } }, AdapterVersion));
    }

    [Fact]
    public void InstallRequiresProfileApprovalAndDigestReferences()
    {
        var request = new InstallRequest(Operation(GameOperation.Install), Artifact(),
            Guid.NewGuid(), Digest, Guid.NewGuid());
        PipelineRequestValidator.Validate(request, AdapterVersion);

        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { InstallationProfileId = Guid.Empty }, AdapterVersion));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { ApprovalId = Guid.Empty }, AdapterVersion));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            request with { ChangePlanDigest = "invalid" }, AdapterVersion));
    }

    [Fact]
    public void ResultMustMatchOperationAndContainValidArtifacts()
    {
        var operationId = Guid.NewGuid();
        var result = new PipelineResult(operationId, PipelineStatus.Succeeded, [], [Artifact()]);
        PipelineRequestValidator.Validate(result, operationId);

        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(result, Guid.NewGuid()));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            result with { Status = (PipelineStatus)99 }, operationId));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            result with { Diagnostics = [new Diagnostic("fixture.error", DiagnosticSeverity.Error, "Failed.")] }, operationId));
        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(
            result with { Artifacts = [Artifact() with { Id = Guid.Empty }] }, operationId));
    }

    [Fact]
    public void VerifiedEvidenceMustHaveNoContradictoryErrors()
    {
        var request = new BuildRequest(Operation(GameOperation.Build), new("r1", null));
        PipelineRequestValidator.Validate(request, AdapterVersion);
        var errorEvidence = request with
        {
            Operation = request.Operation with
            {
                CapabilityEvidence = request.Operation.CapabilityEvidence with
                {
                    Diagnostics = [new Diagnostic("fixture.error", DiagnosticSeverity.Error, "Failed.")]
                }
            }
        };

        Assert.Throws<ArgumentException>(() => PipelineRequestValidator.Validate(errorEvidence, AdapterVersion));
    }

    private static PipelineOperationContext Operation(GameOperation stage) =>
        new(Guid.NewGuid(), Guid.NewGuid(), null, Guid.NewGuid(), Target,
            new(Guid.NewGuid(), Target, stage, CapabilitySupportState.Verified, AdapterVersion,
                GameCapabilities.CurrentSchemaVersion, DateTimeOffset.UtcNow, [], []));

    private static ArtifactRef Artifact() => new(Guid.NewGuid(), "jar", "build/mod.jar", Digest, 256);
}
