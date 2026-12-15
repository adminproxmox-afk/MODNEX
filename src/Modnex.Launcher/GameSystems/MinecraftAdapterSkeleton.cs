using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.GameSystems;

/// <summary>Demo adapter. Reports the planned target and never reads the selected folder.</summary>
public sealed class MinecraftAdapterSkeleton : IGameAdapter
{
    public static GameTarget PlannedTarget { get; } = new(
        "minecraft", "java", "1.20.1", new LoaderSelection(LoaderState.Selected, "forge", "47.4.28"));

    public string GameKey => PlannedTarget.GameKey;
    public string AdapterVersion => "0.0.1-demo";

    public Task<GameCapabilities> GetCapabilitiesAsync(
        GameTarget target, GameOperation operation, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var planned = target == PlannedTarget && operation is GameOperation.Build or GameOperation.Test or GameOperation.Install;
        var diagnostic = planned
            ? new Diagnostic("minecraft.planned", DiagnosticSeverity.Info, $"{operation} is planned and unavailable.")
            : new Diagnostic("minecraft.unsupported", DiagnosticSeverity.Warning, "Unsupported Minecraft target or operation.");

        return Task.FromResult(new GameCapabilities(
            target, operation, planned ? CapabilitySupportState.Planned : CapabilitySupportState.Unsupported, AdapterVersion,
            GameCapabilities.CurrentSchemaVersion, DateTimeOffset.UtcNow,
            [diagnostic.Message], [diagnostic]));
    }

    public Task<DiscoveryResult> DetectInstallationAsync(
        IReadOnlyGameFolder folder, GameTarget? expectedTarget, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var unavailable = new Diagnostic("minecraft.discovery.unavailable", DiagnosticSeverity.Warning,
            "Minecraft installation discovery is not implemented.");
        return Task.FromResult(new DiscoveryResult(DiscoveryStatus.Unsupported, [], [unavailable]));
    }
}
