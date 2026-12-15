using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.GameSystems;

/// <summary>Extension point only. Minecraft discovery is intentionally not implemented.</summary>
public sealed class MinecraftAdapterSkeleton : IGameAdapter, IGameInstallationDiscovery
{
    public string GameKey => "minecraft";

    public Task<GameCapabilities> GetCapabilitiesAsync(GameTarget target, GameOperation operation, CancellationToken cancellationToken) =>
        Task.FromResult(new GameCapabilities(
            Guid.NewGuid(), target, operation, CapabilitySupportState.Planned,
            AdapterVersion: "0.0.0-skeleton", CapabilitySchemaVersion: "1", CheckedAtUtc: DateTimeOffset.UtcNow,
            Limitations: ["Minecraft adapter is a nonfunctional skeleton."],
            Diagnostics: [new Diagnostic("minecraft.adapter.not-implemented", DiagnosticSeverity.Warning, "No Minecraft compatibility has been verified.")]));

    public Task<GameDiscoveryResult> DiscoverInstallationsAsync(GameDiscoveryRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(new GameDiscoveryResult(
            GameDiscoveryOutcome.Unsupported,
            [],
            [new Diagnostic("minecraft.discovery.not-implemented", DiagnosticSeverity.Warning, "Minecraft installation discovery is not implemented.")]));
}
