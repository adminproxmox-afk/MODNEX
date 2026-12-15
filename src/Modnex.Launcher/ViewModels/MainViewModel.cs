using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.Core.Projects;
using System.Collections.ObjectModel;

namespace Modnex.Launcher.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly LauncherConfiguration _configuration;
    private readonly IProjectManager? _projectManager;

    public MainViewModel() : this(LauncherConfiguration.CreateDefault(), null) { }
    public MainViewModel(LauncherConfiguration configuration) : this(configuration, null) { }

    public MainViewModel(LauncherConfiguration configuration, IProjectManager? projectManager)
    {
        _configuration = configuration;
        _projectManager = projectManager;
        if (_projectManager is not null)
            _ = RefreshProjectsAsync();
        else
        {
            IsProjectLoadFailed = true;
            ProjectStatusMessage = "Project storage is unavailable.";
        }
    }

    [ObservableProperty] private string currentPage = "Dashboard";
    [ObservableProperty] private string projectName = "";
    [ObservableProperty] private string projectDescription = "";
    [ObservableProperty] private ModProject? selectedProject;
    [ObservableProperty] private string prompt = "Создай мод, добавляющий новую броню с уникальными характеристиками";
    [ObservableProperty] private string taskBrief = "Выберите игру и сформируйте техническое задание.";
    [ObservableProperty] private string status = "Ready";
    [ObservableProperty] private string projectStatusMessage = "Loading saved projects…";
    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isProjectLoadFailed;

    public ObservableCollection<ModProject> Projects { get; } = [];
    public ObservableCollection<string> Activity { get; } = ["Workspace prepared · demo", "Minecraft added to library"];
    public int ProjectCount => Projects.Count;
    public bool HasNoProjects => !IsBusy && !IsProjectLoadFailed && Projects.Count == 0;
    public bool HasSelectedProject => SelectedProject is not null;
    public bool IsNotBusy => !IsBusy;
    public bool CanUpdateSelectedProject => SelectedProject is not null && !IsBusy;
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
        "Games" => "Your game library",
        "Projects" => "Saved mod projects and workspaces",
        "AI Studio" => "Turn a mod idea into an agent-ready brief",
        "AI Agents" => "Provider integrations are not connected yet",
        "Skills" => "Specialized knowledge catalog",
        "Settings" => "Launcher preferences",
        "Documentation" => "Project guide and implementation status",
        _ => "Your modding workspace at a glance"
    };

    partial void OnCurrentPageChanged(string value)
    {
        OnPropertyChanged(nameof(PageDescription));
        OnPropertyChanged(nameof(IsDashboard)); OnPropertyChanged(nameof(IsGames)); OnPropertyChanged(nameof(IsProjects));
        OnPropertyChanged(nameof(IsStudio)); OnPropertyChanged(nameof(IsAgents)); OnPropertyChanged(nameof(IsSkills));
        OnPropertyChanged(nameof(IsSettings)); OnPropertyChanged(nameof(IsDocumentation));
    }

    partial void OnSelectedProjectChanged(ModProject? value)
    {
        OnPropertyChanged(nameof(HasSelectedProject));
        OnPropertyChanged(nameof(CanUpdateSelectedProject));
        if (value is not null)
        {
            ProjectName = value.Name;
            ProjectDescription = value.Description;
        }
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsNotBusy));
        OnPropertyChanged(nameof(CanUpdateSelectedProject));
        OnPropertyChanged(nameof(HasNoProjects));
    }

    partial void OnIsProjectLoadFailedChanged(bool value) => OnPropertyChanged(nameof(HasNoProjects));

    [RelayCommand] private void Navigate(string page) => CurrentPage = page;

    [RelayCommand]
    private void NewProject()
    {
        SelectedProject = null;
        ProjectName = string.Empty;
        ProjectDescription = string.Empty;
        ProjectStatusMessage = "New draft · Minecraft is illustrative; choose a supported target when target selection is available.";
    }

    [RelayCommand]
    private async Task CreateProject()
    {
        if (_projectManager is null)
        {
            ProjectStatusMessage = "Project storage is unavailable.";
            return;
        }

        IsBusy = true;
        OnPropertyChanged(nameof(IsNotBusy));
        OnPropertyChanged(nameof(HasNoProjects));
        ProjectStatusMessage = "Saving project…";
        try
        {
            var project = await _projectManager.CreateAsync(
                new CreateProjectRequest(ProjectName, new GameTarget("minecraft", null, null,
                    new LoaderSelection(LoaderState.Unspecified)), ProjectDescription, WorkspaceId: null), CancellationToken.None);
            IsProjectLoadFailed = false;
            Projects.Insert(0, project);
            SelectedProject = project;
            NotifyProjectsChanged();
            ProjectStatusMessage = "Project saved. Choose a workspace before starting execution.";
            CurrentPage = "Projects";
        }
        catch (DuplicateProjectNameException)
        {
            ProjectStatusMessage = "A project with this name already exists.";
        }
        catch (ProjectValidationException)
        {
            ProjectStatusMessage = "Enter a project name of up to 120 characters and a description of up to 4,000 characters.";
        }
        catch (ProjectManagerException exception)
        {
            ProjectStatusMessage = exception.Message;
        }
        catch (Exception)
        {
            ProjectStatusMessage = "The project could not be saved. Check local storage and try again.";
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(IsNotBusy));
            OnPropertyChanged(nameof(HasNoProjects));
        }
    }

    [RelayCommand]
    private async Task UpdateProject()
    {
        if (_projectManager is null || SelectedProject is null)
        {
            ProjectStatusMessage = "Select a saved project before updating it.";
            return;
        }

        IsBusy = true;
        OnPropertyChanged(nameof(IsNotBusy));
        ProjectStatusMessage = "Saving changes…";
        try
        {
            var selected = SelectedProject;
            var updated = await _projectManager.UpdateMetadataAsync(selected.Id,
                new UpdateProjectMetadataRequest(ProjectName, selected.Target, ProjectDescription, selected.WorkspaceId), CancellationToken.None);
            var index = Projects.IndexOf(selected);
            if (index >= 0)
                Projects[index] = updated;
            IsProjectLoadFailed = false;
            SelectedProject = updated;
            NotifyProjectsChanged();
            ProjectStatusMessage = "Project changes saved.";
        }
        catch (DuplicateProjectNameException)
        {
            ProjectStatusMessage = "A project with this name already exists.";
        }
        catch (ProjectValidationException)
        {
            ProjectStatusMessage = "Enter a project name of up to 120 characters and a description of up to 4,000 characters.";
        }
        catch (ProjectManagerException exception)
        {
            ProjectStatusMessage = exception.Message;
        }
        catch (Exception)
        {
            ProjectStatusMessage = "The project could not be updated. Reload the project list and try again.";
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(IsNotBusy));
        }
    }

    [RelayCommand]
    private async Task RefreshProjects()
    {
        if (_projectManager is null)
        {
            Projects.Clear();
            IsProjectLoadFailed = true;
            ProjectStatusMessage = "Project storage is unavailable.";
            NotifyProjectsChanged();
            return;
        }

        IsBusy = true;
        OnPropertyChanged(nameof(IsNotBusy));
        OnPropertyChanged(nameof(HasNoProjects));
        ProjectStatusMessage = "Loading saved projects…";
        try
        {
            var projects = await _projectManager.ListAsync(CancellationToken.None);
            IsProjectLoadFailed = false;
            Projects.Clear();
            foreach (var project in projects)
                Projects.Add(project);
            if (SelectedProject is not null)
                SelectedProject = Projects.FirstOrDefault(project => project.Id == SelectedProject.Id);
            ProjectStatusMessage = Projects.Count == 0 ? "No projects saved yet." : $"{Projects.Count} saved project(s).";
            NotifyProjectsChanged();
        }
        catch (ProjectManagerException exception)
        {
            IsProjectLoadFailed = true;
            ProjectStatusMessage = exception.Message;
        }
        catch (Exception)
        {
            IsProjectLoadFailed = true;
            ProjectStatusMessage = "Saved projects could not be loaded. Check local storage and retry.";
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(IsNotBusy));
            OnPropertyChanged(nameof(HasNoProjects));
        }
    }

    [RelayCommand]
    private void GenerateBrief()
    {
        var idea = string.IsNullOrWhiteSpace(Prompt) ? "(no idea provided)" : Prompt.Trim();
        TaskBrief = $"DEMO BRIEF · Minecraft\n\nGoal\n{idea}\n\nScope\n• Define armor set concept and item attributes\n• Identify target loader and game version before implementation\n• Document assets, recipes, balance and validation needs\n\nConstraints\nNo game adapter or agent provider is connected. This brief is illustrative; no files or Minecraft mod are produced.\n\nSelected provider\nCodex · unavailable (integration in development)";
        Activity.Insert(0, "Demo brief generated · no agent executed"); Status = "Demo only · agent not started";
    }

    private async Task RefreshProjectsAsync() => await RefreshProjects().ConfigureAwait(true);

    private void NotifyProjectsChanged()
    {
        OnPropertyChanged(nameof(ProjectCount));
        OnPropertyChanged(nameof(HasNoProjects));
    }
}
