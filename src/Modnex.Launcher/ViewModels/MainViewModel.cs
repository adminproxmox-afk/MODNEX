using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.Core.Contracts;
using System.Collections.ObjectModel;

namespace Modnex.Launcher.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly LauncherConfiguration _configuration;

    public MainViewModel() : this(LauncherConfiguration.CreateDefault()) { }

    public MainViewModel(LauncherConfiguration configuration)
    {
        _configuration = configuration;
    }

    [ObservableProperty] private string currentPage = "Dashboard";
    [ObservableProperty] private string projectName = "Aetherguard Armor";
    [ObservableProperty] private string prompt = "Создай мод, добавляющий новую броню с уникальными характеристиками";
    [ObservableProperty] private string taskBrief = "Выберите игру и сформируйте техническое задание.";
    [ObservableProperty] private string status = "Ready";
    [ObservableProperty] private string searchText = "";
    public ObservableCollection<string> Projects { get; } = ["Aetherguard Armor", "Village ambience", "Starter workspace"];
    public ObservableCollection<string> Activity { get; } = ["Workspace prepared · demo", "Minecraft added to library", "Project Aetherguard Armor created"];
    public string AppearanceLabel => $"Appearance: {_configuration.Theme}";
    public string LanguageLabel => $"Language: {_configuration.PreferredLanguage}";
    public string ProjectsRootLabel => $"Projects folder: {_configuration.ProjectsRoot}";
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
        OnPropertyChanged(nameof(PageDescription));
        OnPropertyChanged(nameof(IsDashboard)); OnPropertyChanged(nameof(IsGames)); OnPropertyChanged(nameof(IsProjects));
        OnPropertyChanged(nameof(IsStudio)); OnPropertyChanged(nameof(IsAgents)); OnPropertyChanged(nameof(IsSkills));
        OnPropertyChanged(nameof(IsSettings)); OnPropertyChanged(nameof(IsDocumentation));
    }

    [RelayCommand] private void Navigate(string page) { CurrentPage = page; }
    [RelayCommand] private void CreateProject() { if (!string.IsNullOrWhiteSpace(ProjectName) && !Projects.Contains(ProjectName)) Projects.Insert(0, ProjectName); CurrentPage = "Projects"; Status = "Demo project created"; }
    [RelayCommand] private void GenerateBrief()
    {
        var idea = string.IsNullOrWhiteSpace(Prompt) ? "(no idea provided)" : Prompt.Trim();
        TaskBrief = $"DEMO BRIEF · Minecraft\n\nGoal\n{idea}\n\nScope\n• Define armor set concept and item attributes\n• Identify target loader and game version before implementation\n• Document assets, recipes, balance and validation needs\n\nConstraints\nNo game adapter or agent provider is connected. This brief is illustrative; no files or Minecraft mod are produced.\n\nSelected provider\nCodex · unavailable (integration in development)";
        Activity.Insert(0, "Demo brief generated · no agent executed"); Status = "Demo only · agent not started";
    }
}
