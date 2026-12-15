using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.GameSystems;

namespace Modnex.Launcher.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private string currentPage = "Dashboard";
    public ProjectsViewModel ProjectsPage { get; } = new();
    public GamesViewModel GamesPage { get; } = new();
    public DashboardViewModel DashboardPage { get; }
    public AiStudioViewModel StudioPage { get; }
    public AiAgentsViewModel AgentsPage { get; } = new();
    public SkillsViewModel SkillsPage { get; } = new();
    public SettingsViewModel SettingsPage { get; }
    public DocumentationViewModel DocumentationPage { get; } = new();

    public MainViewModel()
    {
        StudioPage = new(ProjectsPage.Projects, AgentsPage, SkillsPage);
        SettingsPage = new(AgentsPage);
        DashboardPage = new(StudioPage, SettingsPage, GameRegistry.Minecraft.Metadata.Name);
    }

    public bool IsDashboard => CurrentPage == "Dashboard";
    public bool IsGames => CurrentPage == "Games";
    public bool IsProjects => CurrentPage == "Projects";
    public bool IsStudio => CurrentPage == "AI Studio";
    public bool IsAgents => CurrentPage == "AI Agents";
    public bool IsSkills => CurrentPage == "Skills";
    public bool IsSettings => CurrentPage == "Settings";
    public bool IsDocumentation => CurrentPage == "Documentation";
    public string PageDescription => CurrentPage switch
    {
        "Games" => "Your game library", "Projects" => "Mod projects and workspaces", "AI Studio" => "Draft and review a local mod brief",
        "AI Agents" => "Provider preferences and availability", "Skills" => "Sample topics for your brief", "Settings" => "Session preferences",
        "Documentation" => "Guides included with this build", _ => "Your modding workspace at a glance"
    };
    partial void OnCurrentPageChanged(string value)
    {
        if (IsGames)
            GamesPage.Refresh();
        OnPropertyChanged(nameof(PageDescription));
        OnPropertyChanged(nameof(IsDashboard)); OnPropertyChanged(nameof(IsGames)); OnPropertyChanged(nameof(IsProjects));
        OnPropertyChanged(nameof(IsStudio)); OnPropertyChanged(nameof(IsAgents)); OnPropertyChanged(nameof(IsSkills));
        OnPropertyChanged(nameof(IsSettings)); OnPropertyChanged(nameof(IsDocumentation));
    }

    [RelayCommand]
    private void Navigate(string page)
    {
        if (page == "Projects")
            ProjectsPage.CloseAssetsCommand.Execute(null);
        CurrentPage = page;
    }
}
