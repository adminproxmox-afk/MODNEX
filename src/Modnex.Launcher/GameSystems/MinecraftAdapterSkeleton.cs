using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.GameSystems;

/// <summary>Extension point only. Minecraft discovery is intentionally not implemented.</summary>
public sealed class MinecraftAdapterSkeleton : IGameAdapter
{
    public string GameKey => "minecraft";

    public Task<GameCapabilities> GetCapabilitiesAsync(string? version, CancellationToken cancellationToken) =>
        Task.FromResult(new GameCapabilities(GameKey, version, [], ["Minecraft support is not implemented."]));

    public Task<string?> DetectInstallationAsync(CancellationToken cancellationToken) =>
        throw new NotSupportedException("Minecraft installation detection is not implemented.");
}
