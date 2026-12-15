using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.GameSystems;

namespace Modnex.Launcher.ViewModels;

public partial class GameCardViewModel : ViewModelBase
{
    private readonly GameRegistry registry;
    private readonly GameRegistration game;

    public GameCardViewModel(GameRegistry registry, GameRegistration game)
    {
        this.registry = registry;
        this.game = game;
        gameVersion = game.Target.GameVersion;
        loaderVersion = game.Target.Loader.Version;
    }

    public string Name => game.Metadata.Name;
    public string TargetDescription => TargetLabel(game);
    public string Source => $"{game.Source} catalog v{game.Version}  ·  " +
        (game.Adapter is null ? "No adapter" : $"Adapter {game.Adapter.AdapterVersion}") +
        $"  ·  Schema v{GameCapabilities.CurrentSchemaVersion}";
    public bool UsesLoader => game.Target.Loader.State == LoaderState.Selected;
    public string LoaderLabel => $"{DisplayKey(game.Target.Loader.Key)} version";
    public bool CanCreateDraft => game.Target == GameRegistry.Minecraft.Target && IsDefault;
    public bool IsDefault => ComparisonTarget == game.Target;
    public bool HasResults => Results.Count > 0;

    [ObservableProperty] private string? gameVersion;
    [ObservableProperty] private string? loaderVersion;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasResults))]
    private IReadOnlyList<GameCapabilities> results = [];

    private GameTarget ComparisonTarget => new(game.Target.GameKey, game.Target.Edition, Clean(GameVersion),
        UsesLoader ? new LoaderSelection(LoaderState.Selected, game.Target.Loader.Key, Clean(LoaderVersion))
                   : game.Target.Loader);

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    partial void OnGameVersionChanged(string? value) => Invalidate();
    partial void OnLoaderVersionChanged(string? value) => Invalidate();

    private void Invalidate()
    {
        Results = [];
        OnPropertyChanged(nameof(IsDefault));
        OnPropertyChanged(nameof(CanCreateDraft));
    }

    [RelayCommand]
    private async Task CheckAsync(CancellationToken cancellationToken)
    {
        var target = ComparisonTarget;
        Results = [];
        try
        {
            var reports = await Task.WhenAll(Enum.GetValues<GameOperation>().Select(operation =>
                registry.GetCapabilitiesAsync(target, operation, cancellationToken)));
            if (target == ComparisonTarget)
                Results = reports;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
    }

    [RelayCommand]
    private void Reset()
    {
        GameVersion = game.Target.GameVersion;
        LoaderVersion = game.Target.Loader.Version;
        CheckCommand.Execute(null);
    }

    internal static string TargetLabel(GameRegistration game)
    {
        var target = game.Target;
        var edition = target.Edition == "java" ? "Java Edition" : DisplayKey(target.Edition);
        var loader = target.Loader.State == LoaderState.Selected
            ? $" · {DisplayKey(target.Loader.Key)} {target.Loader.Version}" : "";
        return $"{game.Metadata.SupportStatus} target · {edition} {target.GameVersion}{loader}".Trim();
    }

    private static string DisplayKey(string? key) =>
        string.IsNullOrEmpty(key) ? "" : char.ToUpperInvariant(key[0]) + key[1..];
}
