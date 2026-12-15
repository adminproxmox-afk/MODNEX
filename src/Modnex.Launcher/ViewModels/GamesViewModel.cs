using CommunityToolkit.Mvvm.ComponentModel;

namespace Modnex.Launcher.ViewModels;

public partial class GamesViewModel : ViewModelBase
{
    public string GameName => "Minecraft";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMatch))]
    private string? searchText;

    public bool HasMatch =>
        GameName.Contains(SearchText?.Trim() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
}
