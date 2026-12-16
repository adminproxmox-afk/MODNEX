using System.Collections.Immutable;
using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.GameSystems;

public sealed record GameRegistration(
    GameMetadata Metadata,
    string Source,
    string Version,
    GameTarget Target,
    IGameAdapter? Adapter,
    CapabilitySupportState CatalogStatus = CapabilitySupportState.Planned);

/// <summary>Local catalog. A listing or a matching adapter never grants permission to run a stage.</summary>
public sealed class GameRegistry
{
    public static GameRegistration Minecraft { get; } = new(
        new GameMetadata(MinecraftAdapterSkeleton.PlannedTarget.GameKey, "Minecraft", "Planned Forge support."),
        "Built-in", "1", MinecraftAdapterSkeleton.PlannedTarget, new MinecraftAdapterSkeleton(),
        CapabilitySupportState.Planned);

    public static GameRegistry BuiltIn { get; } = new([Minecraft]);

    private readonly Dictionary<string, GameRegistration> byKey = new(StringComparer.Ordinal);
    public ImmutableArray<GameRegistration> Games { get; }

    public GameRegistry(IEnumerable<GameRegistration> games)
    {
        Games = [.. games];
        foreach (var game in Games)
        {
            ArgumentNullException.ThrowIfNull(game.Metadata);
            ArgumentNullException.ThrowIfNull(game.Target);
            ArgumentException.ThrowIfNullOrWhiteSpace(game.Metadata.Name);
            ArgumentException.ThrowIfNullOrWhiteSpace(game.Metadata.Key);
            ArgumentException.ThrowIfNullOrWhiteSpace(game.Source);
            ArgumentException.ThrowIfNullOrWhiteSpace(game.Version);
            if (!Enum.IsDefined(game.CatalogStatus))
                throw new ArgumentException("Registration has an unknown catalog status.", nameof(games));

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
            report = await adapter.GetCapabilitiesAsync(target, operation, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Unavailable("registry.adapter.failed", "Adapter check failed.", CapabilitySupportState.Unknown);
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (report is null
            || report.ReportId == Guid.Empty
            || report.Target != target
            || report.Operation != operation
            || !string.Equals(report.AdapterVersion, adapter.AdapterVersion, StringComparison.Ordinal)
            || !string.Equals(report.CapabilitySchemaVersion, GameCapabilities.CurrentSchemaVersion, StringComparison.Ordinal)
            || !Enum.IsDefined(report.Support)
            || report.CheckedAtUtc == default
            || report.CheckedAtUtc.Offset != TimeSpan.Zero
            || report.Limitations is null
            || report.Diagnostics is null
            || (report.Support == CapabilitySupportState.Verified
                && (report.Diagnostics.Any(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                    || !report.IsVerifiedFor(target, operation, adapter.AdapterVersion))))
            return Unavailable("registry.report.invalid", "Incompatible adapter report.", CapabilitySupportState.Unknown);

        return report;

        GameCapabilities Unavailable(string code, string message,
            CapabilitySupportState support = CapabilitySupportState.Unsupported) =>
            new(Guid.NewGuid(), target, operation, support, adapter?.AdapterVersion ?? string.Empty,
                GameCapabilities.CurrentSchemaVersion, DateTimeOffset.UtcNow,
                [message], [new Diagnostic(code, DiagnosticSeverity.Warning, message)]);
    }
}
