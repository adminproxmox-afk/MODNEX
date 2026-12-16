using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.GameSystems;

namespace Modnex.Launcher.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string currentPage = "Dashboard";

    public ProjectsViewModel ProjectsPage { get; }
    public GamesViewModel GamesPage { get; }
    public DashboardViewModel DashboardPage { get; }
    public AiStudioViewModel StudioPage { get; }
    public AiAgentsViewModel AgentsPage { get; }
    public SkillsViewModel SkillsPage { get; }
    public SettingsViewModel SettingsPage { get; }
    public DocumentationViewModel DocumentationPage { get; }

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
        "Games" => "Your game library",
        "Projects" => "Saved mod projects and workspaces",
        "AI Studio" => "Draft and review a local mod brief",
        "AI Agents" => "Provider preferences and availability",
        "Skills" => "Sample topics for your brief",
        "Settings" => "Session preferences",
        "Documentation" => "Guides included with this build",
        _ => "Your modding workspace at a glance"
    };

    public MainViewModel() : this(LauncherConfiguration.CreateDefault(), projectManager: null)
    {
    }

    public MainViewModel(LauncherConfiguration configuration, IProjectManager? projectManager)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        AgentsPage = new AiAgentsViewModel();
        SkillsPage = new SkillsViewModel();
        ProjectsPage = new ProjectsViewModel(projectManager);
        GamesPage = new GamesViewModel();
        StudioPage = new AiStudioViewModel(ProjectsPage.Projects, AgentsPage, SkillsPage);
        SettingsPage = new SettingsViewModel(AgentsPage, configuration);
        DashboardPage = new DashboardViewModel(StudioPage, SettingsPage, GameRegistry.Minecraft.Metadata.Name);
        DocumentationPage = new DocumentationViewModel();
    }

    partial void OnCurrentPageChanged(string value)
    {
        if (IsGames)
            GamesPage.Refresh();

        OnPropertyChanged(nameof(PageDescription));
        OnPropertyChanged(nameof(IsDashboard));
        OnPropertyChanged(nameof(IsGames));
        OnPropertyChanged(nameof(IsProjects));
        OnPropertyChanged(nameof(IsStudio));
        OnPropertyChanged(nameof(IsAgents));
        OnPropertyChanged(nameof(IsSkills));
        OnPropertyChanged(nameof(IsSettings));
        OnPropertyChanged(nameof(IsDocumentation));
    }

    [RelayCommand]
    private void Navigate(string page)
    {
        if (page == "Projects")
            ProjectsPage.CloseAssetsCommand.Execute(null);

        CurrentPage = page;
    }
}
