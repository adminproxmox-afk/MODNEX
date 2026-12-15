using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.GameSystems;

/// <summary>Demo adapter. Reports unsupported operations and never reads the selected folder.</summary>
public sealed class MinecraftAdapterSkeleton : IGameAdapter
{
    public string GameKey => "minecraft";
    public string AdapterVersion => "0.0.0-demo";

    private static readonly Diagnostic Unavailable = new(
        "minecraft.unavailable", DiagnosticSeverity.Warning, "Minecraft support is not implemented.");

    public Task<GameCapabilities> GetCapabilitiesAsync(
        GameTarget target, GameOperation operation, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new GameCapabilities(
            target, operation, CapabilitySupportState.Unsupported, AdapterVersion,
            GameCapabilities.CurrentSchemaVersion, DateTimeOffset.UtcNow,
            [Unavailable.Message], [Unavailable]));
    }

    public Task<DiscoveryResult> DetectInstallationAsync(
        IReadOnlyGameFolder folder, GameTarget? expectedTarget, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new DiscoveryResult(DiscoveryStatus.Unsupported, [], [Unavailable]));
    }
}
