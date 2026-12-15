using CommunityToolkit.Mvvm.ComponentModel;
using Modnex.Launcher.GameSystems;

namespace Modnex.Launcher.ViewModels;

public partial class GamesViewModel : ViewModelBase
{
    public string GameName => "Minecraft";
    public static string PlannedTargetLabel
    {
        get
        {
            var target = MinecraftAdapterSkeleton.PlannedTarget;
            return $"Planned target · Java Edition {target.GameVersion} · Forge {target.Loader.Version}";
        }
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMatch))]
    private string? searchText;

    public bool HasMatch =>
        GameName.Contains(SearchText?.Trim() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
}
