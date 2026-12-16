using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.GameSystems;

/// <summary>Reports the planned Forge target only; it never inspects installations or claims executable support.</summary>
public sealed class MinecraftAdapterSkeleton : IGameAdapter, IGameInstallationDiscovery
{
    public static GameTarget PlannedTarget { get; } = new(
        "minecraft", "java", "1.20.1", new LoaderSelection(LoaderState.Selected, "forge", "47.4.28"));

    public string GameKey => PlannedTarget.GameKey;
    public string AdapterVersion => "0.0.2-demo";

    public Task<GameCapabilities> GetCapabilitiesAsync(
        GameTarget target,
        GameOperation operation,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var operationName = operation switch
        {
            GameOperation.Build => "Build",
            GameOperation.Test => "Test",
            GameOperation.Install => "Install",
            _ => null
        };
        var exactTarget = target == PlannedTarget;
        var support = exactTarget && operationName is not null
            ? CapabilitySupportState.Planned
            : CapabilitySupportState.Unsupported;
        var message = (exactTarget, operationName) switch
        {
            (true, "Build") => "The Forge sample builds outside the launcher.",
            (true, "Test") => "The packaged mod still needs a client check.",
            (true, "Install") => "Installation and rollback are unavailable.",
            (_, null) => "Unknown game operation.",
            _ => "Requires Java Edition 1.20.1 and Forge 47.4.28."
        };
        var diagnostic = new Diagnostic(
            exactTarget ? "minecraft.target.planned" : "minecraft.target.unsupported",
            exactTarget ? DiagnosticSeverity.Info : DiagnosticSeverity.Warning,
            message);

        return Task.FromResult(new GameCapabilities(
            Guid.NewGuid(), target, operation, support, AdapterVersion,
            GameCapabilities.CurrentSchemaVersion, DateTimeOffset.UtcNow,
            [message], [diagnostic]));
    }

    public Task<GameDiscoveryResult> DiscoverInstallationsAsync(
        GameDiscoveryRequest request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(request);

        return Task.FromResult(new GameDiscoveryResult(
            GameDiscoveryOutcome.Unsupported,
            [],
            [new Diagnostic(
                "minecraft.discovery.not-implemented",
                DiagnosticSeverity.Warning,
                "Minecraft installation discovery is not implemented.")]));
    }
}
