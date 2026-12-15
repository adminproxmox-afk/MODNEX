using CommunityToolkit.Mvvm.ComponentModel;
using Modnex.Launcher.GameSystems;

namespace Modnex.Launcher.ViewModels;

public partial class GamesViewModel : ViewModelBase
{
    private readonly GameCardViewModel[] cards;

    public GamesViewModel() : this(GameRegistry.BuiltIn) { }

    public GamesViewModel(GameRegistry registry)
    {
        cards = registry.Games.Select(game => new GameCardViewModel(registry, game)).ToArray();
    }

    public static string PlannedTargetLabel => GameCardViewModel.TargetLabel(GameRegistry.Minecraft);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(VisibleGames))]
    [NotifyPropertyChangedFor(nameof(HasMatch))]
    private string? searchText;

    public IEnumerable<GameCardViewModel> VisibleGames => cards.Where(card =>
        card.Name.Contains(SearchText?.Trim() ?? string.Empty, StringComparison.OrdinalIgnoreCase));

    public bool HasMatch => VisibleGames.Any();

    public void Refresh()
    {
        foreach (var card in cards)
            if (card.CheckCommand.CanExecute(null))
                card.CheckCommand.Execute(null);
    }
}
