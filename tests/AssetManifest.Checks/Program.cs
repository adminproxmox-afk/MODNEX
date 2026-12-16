using System.Text.Json.Nodes;
using Modnex.Launcher.AssetPipeline;
using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.ViewModels;

var checks = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException(name);
    checks++;
}

void Reject(string json, string name)
{
    try
    {
        AssetManifest.Parse(json);
        throw new InvalidOperationException($"Accepted {name}");
    }
    catch (FormatException error)
    {
        Check(!string.IsNullOrWhiteSpace(error.Message), name);
    }
}

var sample = SessionAssetCatalog.ReadSample();
var json = sample.ToJson();
var texture = sample.Assets[0];
Check(sample.Assets.Length == 3 && sample.Assets[1].License is null, "Example and missing license");
Check(AssetManifest.Parse(json).ToJson() == json, "Stable JSON round trip");
Check(AssetManifest.Parse(AssetManifest.Empty.ToJson()).Assets.IsEmpty, "Empty round trip");
Check(texture.GetContentHash() != texture.SourceSha256 &&
      texture.GetContentHash() == texture.History.Single().OutputSha256, "Transformed digest");
Check(sample.Assets[2].GetContentHash() == sample.Assets[2].SourceSha256, "Unchanged digest");

string Change(Action<JsonArray> edit)
{
    var document = JsonNode.Parse(json)!;
    edit(document["assets"]!.AsArray());
    return document.ToJsonString();
}

foreach (var path in new[] { "", "/x.png", @"C:\x.png", "a//x.png", "../x.png", "a/./x.png",
    "x.png:stream", "con.png", "lpt1/test.png", "space /x.png", "file.exe", "X.png", new string('a', 241) + ".png" })
    Reject(Change(a => a[0]!["relativePath"] = path), path);
foreach (var source in new[] { " ", "file:///tmp/a", "https://user:pass@example.org/a",
    "https://example.org/a?key=test", @"C:\private\file.png", "/tmp/file", "a\nb" })
    Reject(Change(a => a[0]!["source"] = source), "invalid source");
Reject(Change(a => a.Add(a[0]!.DeepClone())), "duplicate path");
Reject(Change(a => a[0] = null), "null asset");
Reject(Change(a => a[0]!["history"] = null), "null history");
Reject(Change(a => a[0]!["history"]![0] = null), "null step");
Reject(Change(a => a[0]!["history"]![0]!["outputSha256"] = "bad"), "output digest");
Reject(Change(a => a[0]!["sourceSha256"] = texture.SourceSha256.ToUpperInvariant()), "uppercase digest");
Reject(Change(a => a[0]!["origin"] = "Unknown"), "unknown origin");
Reject(Change(a => a[0]!["origin"] = "Original, ThirdParty"), "combined origin values");
Reject(Change(a => a[0]!["kind"] = "Texture, Model"), "combined kind values");
Reject(Change(a => a[0]!["kind"] = 1), "numeric kind");
Reject(Change(a => a[0]!["license"] = "  "), "blank license");
Reject(Change(a => a[0]!["importSettings"] = new string('x', 257)), "settings bound");
Reject(Change(a => a[0]!.AsObject().Remove("attribution")), "omitted credit");
Reject(Change(a => a[0]!["unexpected"] = true), "unknown field");
Reject(Change(a => a[0]!["contentHash"] = texture.SourceSha256), "conflicting computed digest");
Check(AssetManifest.Parse(Change(a => a[0]!["attribution"] = "Художник")).ToJson().Contains("Художник"),
    "Readable Cyrillic credit");
Reject(Change(a =>
{
    var history = a[0]!["history"]!.AsArray();
    while (history.Count <= 8) history.Add(history[0]!.DeepClone());
}), "history bound");
Reject(Change(a =>
{
    while (a.Count <= AssetManifest.MaxEntries) a.Add(a[0]!.DeepClone());
}), "entry bound");
Reject("""{"schemaVersion":2,"assets":[]}""", "schema version");
Reject("""{"schemaVersion":1,"schemaVersion":1,"assets":[]}""", "duplicate key");
Reject("""{"schemaVersion":1,"assets":null}""", "null collection");
Reject(new string(' ', AssetManifest.MaxBytes) + "{}", "input size");
Reject("{", "malformed JSON");

var store = new SessionAssetCatalog();
IAssetCatalog inventory = store;
var id = Guid.NewGuid();
store.Set(id, sample);
var entries = await inventory.ListAsync(id, default);
Check(entries.Count == 3 && entries[0] == new AssetDescriptor(texture.RelativePath, "Texture", texture.GetContentHash()),
    "Shared inventory projection");
Check((await inventory.ListAsync(Guid.NewGuid(), default)).Count == 0, "Project isolation");
try
{
    await inventory.ListAsync(id, new CancellationToken(true));
    throw new InvalidOperationException("Ignored cancellation");
}
catch (OperationCanceledException) { checks++; }

var projects = new ProjectsViewModel { ProjectName = "Test draft" };
projects.SaveProjectCommand.Execute(null);
projects.OpenAssetsCommand.Execute("Test draft");
var assets = projects.SelectedAssets!;
Check(!assets.HasEntries, "Unseeded project");
assets.EditCommand.Execute(null);
assets.InsertSampleCommand.Execute(null);
Check(!assets.InsertSampleCommand.CanExecute(null), "Do not replace an edited draft with sample data");
assets.ApplyCommand.Execute(null);
Check(assets.Entries.Count == 3 && !assets.IsEditing, "Apply");
assets.EditCommand.Execute(null);
assets.Json = "{}";
assets.ApplyCommand.Execute(null);
Check(assets.Error is not null && assets.IsEditing && assets.Entries.Count == 3, "Atomic invalid edit");
assets.CancelCommand.Execute(null);
Check(assets.Error is null && !assets.IsEditing && assets.Entries.Count == 3, "Cancel");
assets.EditCommand.Execute(null);
assets.Json = Change(a => a[1]!["license"] = "Example updated terms");
assets.ApplyCommand.Execute(null);
projects.CloseAssetsCommand.Execute(null);
projects.OpenAssetsCommand.Execute("Aetherguard Armor");
Check(projects.SelectedAssets!.Entries[1].License is null, "Seed unchanged");
projects.OpenAssetsCommand.Execute("Test draft");
Check(projects.SelectedAssets!.Entries[1].License == "Example updated terms", "Reopen");
var shell = new MainViewModel();
shell.NavigateCommand.Execute("Projects");
shell.ProjectsPage.OpenAssetsCommand.Execute("Starter workspace");
shell.ProjectsPage.SelectedAssets!.EditCommand.Execute(null);
shell.ProjectsPage.SelectedAssets.Json = "in progress";
shell.NavigateCommand.Execute("Dashboard");
shell.NavigateCommand.Execute("Projects");
Check(!shell.ProjectsPage.ShowingAssets, "Return to project form");
shell.ProjectsPage.OpenAssetsCommand.Execute("Starter workspace");
Check(shell.ProjectsPage.SelectedAssets!.Json == "in progress", "Keep unsubmitted edits on navigation");
Console.WriteLine($"Passed {checks} asset checks.");
