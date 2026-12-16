using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly LauncherConfiguration _configuration;

    public AiAgentsViewModel Agents { get; }
    public string AppearanceSummary => $"{_configuration.Theme} theme · {_configuration.PreferredLanguage}";
    public string StorageSummary => $"Projects are stored locally in {_configuration.ProjectsRoot}. Assets, briefs, and preferences are session-only.";

    public SettingsViewModel(AiAgentsViewModel agents, LauncherConfiguration configuration)
    {
        Agents = agents;
        _configuration = configuration;
    }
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
