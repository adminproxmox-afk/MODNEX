using System.Collections.Immutable;
using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.GameSystems;

public sealed record GameRegistration(
    GameMetadata Metadata, string Source, string Version, GameTarget Target, IGameAdapter? Adapter);

/// <summary>Local catalog. A listing or a matching adapter never grants permission to run a stage.</summary>
public sealed class GameRegistry
{
    public static GameRegistration Minecraft { get; } = new(
        new GameMetadata(MinecraftAdapterSkeleton.PlannedTarget.GameKey, "Minecraft", CapabilitySupportState.Planned),
        "Built-in", "1", MinecraftAdapterSkeleton.PlannedTarget, new MinecraftAdapterSkeleton());

    public static GameRegistry BuiltIn { get; } = new([Minecraft]);

    private readonly Dictionary<string, GameRegistration> byKey = new(StringComparer.Ordinal);
    public ImmutableArray<GameRegistration> Games { get; }

    public GameRegistry(IEnumerable<GameRegistration> games)
    {
        Games = [.. games];
        foreach (var game in Games)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(game.Metadata.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(game.Source);
            ArgumentException.ThrowIfNullOrWhiteSpace(game.Version);
            var key = game.Metadata.Key;
            if (key != game.Target.GameKey || game.Adapter is { } adapter &&
                (adapter.GameKey != key || string.IsNullOrWhiteSpace(adapter.AdapterVersion)))
                throw new ArgumentException("Registration, target and versioned adapter must agree.", nameof(games));
            if (!byKey.TryAdd(key, game))
                throw new ArgumentException($"Duplicate game key '{key}'.", nameof(games));
        }
    }

    public async Task<GameCapabilities> GetCapabilitiesAsync(
        GameTarget target, GameOperation operation, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        byKey.TryGetValue(target.GameKey, out var game);
        var adapter = game?.Adapter;
        if (!Enum.IsDefined(operation))
            return Unavailable("registry.operation.unsupported", "Unknown operation.");
        if (game is null)
            return Unavailable("registry.game.unknown", "Game is not in the catalog.");
        if (adapter is null)
            return Unavailable("registry.adapter.missing", "No adapter is registered for this game.");

        GameCapabilities report;
        try
        {
            report = await adapter.GetCapabilitiesAsync(target, operation, cancellationToken);
        }
        catch (Exception)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Unavailable("registry.adapter.failed", "Adapter check failed.", CapabilitySupportState.Unknown);
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (report is null || report.Target != target || report.Operation != operation ||
            report.AdapterVersion != adapter.AdapterVersion ||
            report.CapabilitySchemaVersion != GameCapabilities.CurrentSchemaVersion ||
            !Enum.IsDefined(report.Support) || report.CheckedAtUtc == default || report.CheckedAtUtc.Offset != TimeSpan.Zero ||
            report.Limitations.IsDefault || report.Diagnostics.IsDefault ||
            (report.Support == CapabilitySupportState.Verified &&
             !report.IsVerifiedFor(target, operation, adapter.AdapterVersion)))
            return Unavailable("registry.report.invalid", "Incompatible adapter report.", CapabilitySupportState.Unknown);

        return report;

        GameCapabilities Unavailable(string code, string message,
            CapabilitySupportState support = CapabilitySupportState.Unsupported) =>
            new(target, operation, support, adapter?.AdapterVersion ?? string.Empty,
                GameCapabilities.CurrentSchemaVersion, DateTimeOffset.UtcNow,
                [message], [new Diagnostic(code, DiagnosticSeverity.Warning, message)]);
    }
}
