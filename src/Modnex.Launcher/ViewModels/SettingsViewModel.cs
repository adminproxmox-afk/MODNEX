using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Modnex.Launcher.ViewModels;

public partial class SettingsViewModel(AiAgentsViewModel agents) : ViewModelBase
{
    public AiAgentsViewModel Agents { get; } = agents;
    [ObservableProperty] private bool showActivity = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCompact))]
    private bool compactSidebar;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCompact))]
    private bool narrowWindow;

    public bool IsCompact => NarrowWindow || CompactSidebar;

    [RelayCommand]
    private void RestoreDefaults()
    {
        ShowActivity = true;
        CompactSidebar = false;
        Agents.Preferred = Agents.Providers[0];
    }
}
