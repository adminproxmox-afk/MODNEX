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

    public MainViewModel()
    {
        DashboardPage = new DashboardViewModel(ProjectsPage.Projects, GameRegistry.Minecraft.Metadata.Name);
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
        "Games" => "Your game library", "Projects" => "Mod projects and workspaces", "AI Studio" => "Turn a mod idea into an agent-ready brief",
        "AI Agents" => "Provider integrations are not connected yet", "Skills" => "Specialized knowledge catalog", "Settings" => "Launcher preferences",
        "Documentation" => "Project guide and implementation status", _ => "Your modding workspace at a glance"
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
