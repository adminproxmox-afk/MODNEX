using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.GameSystems;
using Modnex.Launcher.ViewModels;

var checks = 0;
void Check(bool condition, string name)
{
    if (!condition)
        throw new InvalidOperationException(name);
    checks++;
}

var registry = GameRegistry.BuiltIn;
var game = GameRegistry.Minecraft;
var forge = new LoaderSelection(LoaderState.Selected, "forge", "47.4.28");
var target = new GameTarget("minecraft", "java", "1.20.1", forge);
Check(game.Target == target && registry.Games.Contains(game), "Built-in Minecraft pin");

GameTarget[] unsupported =
[
    new("unknown", null, null, new(LoaderState.Unspecified)), new("Minecraft", "java", "1.20.1", forge),
    new("minecraft", null, "1.20.1", forge), new("minecraft", "bedrock", "1.20.1", forge),
    new("minecraft", "java", null, forge), new("minecraft", "java", "1.20.2", forge),
    new("minecraft", "java", "1.20.1", new(LoaderState.Unspecified)),
    new("minecraft", "java", "1.20.1", new(LoaderState.NotApplicable)),
    new("minecraft", "java", "1.20.1", new(LoaderState.Selected, "fabric", "47.4.28")),
    new("minecraft", "java", "1.20.1", new(LoaderState.Selected, "forge")),
    new("minecraft", "java", "1.20.1", new(LoaderState.Selected, "forge", "47.4.29"))
];
foreach (var operation in Enum.GetValues<GameOperation>())
{
    var planned = await registry.GetCapabilitiesAsync(target, operation, default);
    Check(planned.Support == CapabilitySupportState.Planned && planned.Operation == operation &&
          planned.Target == target && planned.AdapterVersion == game.Adapter!.AdapterVersion &&
          planned.CapabilitySchemaVersion == GameCapabilities.CurrentSchemaVersion &&
          !planned.IsVerifiedFor(target, operation, planned.AdapterVersion), $"Planned {operation}");
    foreach (var other in unsupported)
    {
        var result = await registry.GetCapabilitiesAsync(other, operation, default);
        Check(result.Support == CapabilitySupportState.Unsupported &&
              result.Operation == operation && result.Target == other &&
              result.Diagnostics.Count > 0 && result.Limitations.Count > 0, $"{operation} rejected {other}");
    }
}
Check((await registry.GetCapabilitiesAsync(target, (GameOperation)99, default)).Support ==
    CapabilitySupportState.Unsupported, "Unsupported operation");
var missing = new GameRegistry([game with { Adapter = null }]);
Check((await missing.GetCapabilitiesAsync(target, GameOperation.Install, default)).Diagnostics.Single().Code ==
    "registry.adapter.missing", "Missing adapter");

void RejectRegistration(params GameRegistration[] entries)
{
    try
    {
        _ = new GameRegistry(entries);
        throw new InvalidOperationException("Accepted invalid registration");
    }
    catch (ArgumentException) { checks++; }
}
RejectRegistration(game, game);
RejectRegistration(game with { Target = new("other", null, null, new(LoaderState.Unspecified)) });
RejectRegistration(game with { Version = " " });
var otherGame = new GameRegistration(new("other", "Another game", "Fixture game"),
    "Test", "1", new("other", null, null, new(LoaderState.Unspecified)), null, CapabilitySupportState.Unknown);
RejectRegistration(otherGame with { Adapter = game.Adapter });
var catalog = new GamesViewModel(new([game, otherGame])) { SearchText = "ANOTHER" };
Check(catalog.VisibleGames.Single().Name == "Another game", "Filter multiple entries");

using var cancelled = new CancellationTokenSource();
cancelled.Cancel();
try
{
    await registry.GetCapabilitiesAsync(target, GameOperation.Test, cancelled.Token);
    throw new InvalidOperationException("Ignored cancellation");
}
catch (OperationCanceledException) { checks++; }

var valid = new GameCapabilities(Guid.NewGuid(), target, GameOperation.Build, CapabilitySupportState.Verified,
    "fixture", GameCapabilities.CurrentSchemaVersion, DateTimeOffset.UtcNow, [], []);
var adapter = new TestAdapter { Report = valid };
var testRegistry = new GameRegistry([game with { Adapter = adapter }]);
Check(await testRegistry.GetCapabilitiesAsync(target, GameOperation.Build, default) == valid,
    "Matching evidence retained");
adapter.Report = valid with { Diagnostics = [new Diagnostic("fixture.error", DiagnosticSeverity.Error, "Failed.")] };
Check((await testRegistry.GetCapabilitiesAsync(target, GameOperation.Build, default)).Support == CapabilitySupportState.Unknown,
    "Error diagnostics invalidate verified evidence");
adapter.Report = valid;
Check((await testRegistry.GetCapabilitiesAsync(target, GameOperation.Test, default)).Support ==
    CapabilitySupportState.Unknown, "Build cannot verify Test");
adapter.Report = valid with { Support = CapabilitySupportState.Partial };
Check((await testRegistry.GetCapabilitiesAsync(target, GameOperation.Build, default)).Support ==
    CapabilitySupportState.Partial, "Partial status is preserved");
adapter.Report = valid with { Target = unsupported[4] };
Check((await testRegistry.GetCapabilitiesAsync(unsupported[4], GameOperation.Build, default)).Support ==
    CapabilitySupportState.Unknown, "Incomplete target cannot be verified");
foreach (var invalid in new[]
{
    valid with { Target = unsupported[4] }, valid with { AdapterVersion = "old" },
    valid with { CapabilitySchemaVersion = "0" }, valid with { CheckedAtUtc = default },
    valid with { CheckedAtUtc = valid.CheckedAtUtc.ToOffset(TimeSpan.FromHours(2)) },
    valid with { Support = (CapabilitySupportState)99 }, valid with { Limitations = null! }
})
{
    adapter.Report = invalid;
    var result = await testRegistry.GetCapabilitiesAsync(target, GameOperation.Build, default);
    Check(result.Support == CapabilitySupportState.Unknown &&
          result.Diagnostics.Single().Code == "registry.report.invalid", "Discard mismatched evidence");
}
adapter.Report = null;
var failure = await testRegistry.GetCapabilitiesAsync(target, GameOperation.Build, default);
Check(failure.Support == CapabilitySupportState.Unknown &&
      failure.Diagnostics.Single().Code == "registry.adapter.failed", "Adapter exception");

var page = new GamesViewModel(registry) { SearchText = " ecRA " };
var card = page.VisibleGames.Single();
await card.CheckCommand.ExecuteAsync(null);
Check(card.CanCreateDraft && card.Results.Count == 3, "Default target");
card.LoaderVersion = "47.4.29";
Check(!card.HasResults && !card.CanCreateDraft, "Editing clears prior evidence");
await card.CheckCommand.ExecuteAsync(null);
Check(card.Results.Count == 3 && card.Results.All(r => r.Support == CapabilitySupportState.Unsupported),
    "Version comparison");
card.ResetCommand.Execute(null);
await card.CheckCommand.ExecutionTask!;
Check(card.IsDefault && card.Results.Count == 3 && card.Results.All(r => r.Target == target), "Reset");
page.SearchText = "unknown";
Check(!page.HasMatch, "Empty search results");
Console.WriteLine($"Passed {checks} game registry checks.");

sealed class TestAdapter : IGameAdapter
{
    public string GameKey => "minecraft";
    public string AdapterVersion => "fixture";
    public GameCapabilities? Report { get; set; }
    public Task<GameCapabilities> GetCapabilitiesAsync(GameTarget target, GameOperation operation,
        CancellationToken cancellationToken) => Task.FromResult(Report ?? throw new InvalidOperationException());
}
