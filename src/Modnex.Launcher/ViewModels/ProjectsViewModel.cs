using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.AssetPipeline;
using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.Core.Projects;

namespace Modnex.Launcher.ViewModels;

public partial class ProjectsViewModel : ViewModelBase
{
    private readonly IProjectManager? _projectManager;
    private readonly SessionAssetCatalog _catalog = new();
    private readonly Dictionary<string, ModProject> _projectRecords = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ProjectAssetsViewModel> _assetPages = new(StringComparer.OrdinalIgnoreCase);

    public ObservableCollection<string> Projects { get; } = [];
    public bool IsDemoMode => _projectManager is null;
    public string StorageMessage => IsDemoMode
        ? "Demo projects are cleared when you close the launcher."
        : "Projects are saved locally. Workspace selection is not connected yet.";
    public int ProjectCount => Projects.Count;
    public bool HasNoProjects => !IsBusy && !IsProjectLoadFailed && Projects.Count == 0;
    public Task InitialLoad { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowingAssets))]
    private ProjectAssetsViewModel? selectedAssets;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditingProject))]
    [NotifyPropertyChangedFor(nameof(ProjectFormTitle))]
    [NotifyPropertyChangedFor(nameof(SaveButtonText))]
    private ModProject? editingProject;

    [ObservableProperty]
    private string? projectName;

    [ObservableProperty]
    private string? projectDescription;

    [ObservableProperty]
    private string? errorMessage;

    [ObservableProperty]
    private string? successMessage;

    [ObservableProperty]
    private string projectStatusMessage = "Loading saved projects…";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private bool isProjectLoadFailed;

    public ProjectsViewModel(IProjectManager? projectManager = null)
    {
        _projectManager = projectManager;
        if (_projectManager is null)
        {
            LoadDemoProjects();
            InitialLoad = Task.CompletedTask;
        }
        else
        {
            InitialLoad = RefreshProjectsAsync();
        }
    }

    public bool ShowingAssets => SelectedAssets is not null;
    public bool IsEditingProject => EditingProject is not null;
    public string ProjectFormTitle => IsEditingProject ? "Edit project draft" : "New project draft";
    public string SaveButtonText => IsEditingProject ? "Save changes" : "Create project";

    private void LoadDemoProjects()
    {
        AddProject(CreateDemoProject("Aetherguard Armor"), SessionAssetCatalog.ReadSample());
        AddProject(CreateDemoProject("Village ambience"), AssetManifest.Empty);
        AddProject(CreateDemoProject("Starter workspace"), AssetManifest.Empty);
        ProjectStatusMessage = "Three demo projects are available for this session.";
    }

    private static ModProject CreateDemoProject(string name)
    {
        var now = DateTimeOffset.UtcNow;
        return new ModProject(
            Guid.NewGuid(), name, IncompleteTarget(), string.Empty, null,
            ProjectStatus.Draft, now, now);
    }

    private void AddProject(ModProject project, AssetManifest? manifest = null)
    {
        _projectRecords[project.Name] = project;
        Projects.Add(project.Name);

        if (manifest is not null)
            _catalog.Set(project.Id, manifest);
        else if (_catalog.Get(project.Id).Assets.IsEmpty)
            _catalog.Set(project.Id, AssetManifest.Empty);

        _assetPages[project.Name] = CreateAssetPage(project);
        NotifyProjectsChanged();
    }

    private ProjectAssetsViewModel CreateAssetPage(ModProject project) =>
        new(project.Name, project.Id, _catalog);

    [RelayCommand]
    private void OpenAssets(string projectName)
    {
        if (_assetPages.TryGetValue(projectName, out var page))
            SelectedAssets = page;
    }

    [RelayCommand]
    private void CloseAssets() => SelectedAssets = null;

    [RelayCommand]
    private void EditProject(string projectName)
    {
        if (!_projectRecords.TryGetValue(projectName, out var project))
            return;

        EditingProject = project;
        ProjectName = project.Name;
        ProjectDescription = project.Description;
        ErrorMessage = null;
        SuccessMessage = null;
        ProjectStatusMessage = $"Editing {project.Name}.";
    }

    [RelayCommand]
    private void CancelEdit()
    {
        EditingProject = null;
        ProjectName = string.Empty;
        ProjectDescription = string.Empty;
        ErrorMessage = null;
        SuccessMessage = null;
        ProjectStatusMessage = "Project changes discarded.";
    }

    [RelayCommand]
    private async Task SaveProject()
    {
        ErrorMessage = null;
        SuccessMessage = null;

        var name = ProjectName?.Trim();
        var description = ProjectDescription?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name))
        {
            ErrorMessage = "Enter a project name.";
            return;
        }

        if (name.Length > 120 || description.Length > 4000)
        {
            ErrorMessage = "Project names are limited to 120 characters and descriptions to 4,000 characters.";
            return;
        }

        var oldName = EditingProject?.Name;
        if (Projects.Any(existing =>
                !string.Equals(existing, oldName, StringComparison.OrdinalIgnoreCase)
                && string.Equals(existing, name, StringComparison.OrdinalIgnoreCase)))
        {
            ErrorMessage = "A project with this name already exists.";
            return;
        }

        IsBusy = true;
        try
        {
            var saved = EditingProject is null
                ? await CreateSavedProjectAsync(name, description).ConfigureAwait(true)
                : await UpdateSavedProjectAsync(EditingProject, name, description).ConfigureAwait(true);

            if (saved is null)
                return;

            if (EditingProject is null)
            {
                AddProject(saved);
                ProjectStatusMessage = IsDemoMode
                    ? $"Created “{saved.Name}” for this session."
                    : "Project saved locally as a draft. Choose a target before planning.";
            }
            else
            {
                ReplaceProject(EditingProject, saved);
                ProjectStatusMessage = "Project changes saved.";
            }

            EditingProject = null;
            ProjectName = string.Empty;
            ProjectDescription = string.Empty;
            SuccessMessage = ProjectStatusMessage;
        }
        catch (DuplicateProjectNameException)
        {
            ErrorMessage = "A project with this name already exists.";
        }
        catch (ProjectValidationException exception)
        {
            ErrorMessage = exception.Errors.Contains("name_length_invalid")
                ? "Enter a project name of up to 120 characters."
                : "Project details are invalid. Check the name, target, and description.";
        }
        catch (ProjectManagerException exception)
        {
            ErrorMessage = exception.Message;
            ProjectStatusMessage = exception.Message;
        }
        catch (Exception)
        {
            ErrorMessage = "The project could not be saved. Check local storage and try again.";
            ProjectStatusMessage = ErrorMessage;
        }
        finally
        {
            IsBusy = false;
            NotifyProjectsChanged();
        }
    }

    [RelayCommand]
    private async Task RefreshProjects()
    {
        await RefreshProjectsAsync().ConfigureAwait(true);
    }

    private async Task<ModProject?> CreateSavedProjectAsync(string name, string description)
    {
        if (_projectManager is null)
            return CreateDemoProject(name) with { Description = description };

        return await _projectManager.CreateAsync(
            new CreateProjectRequest(name, IncompleteTarget(), description, WorkspaceId: null),
            CancellationToken.None).ConfigureAwait(true);
    }

    private async Task<ModProject?> UpdateSavedProjectAsync(ModProject current, string name, string description)
    {
        if (_projectManager is null)
        {
            return current with
            {
                Name = name,
                Description = description,
                UpdatedAt = DateTimeOffset.UtcNow
            };
        }

        return await _projectManager.UpdateMetadataAsync(
            current.Id,
            new UpdateProjectMetadataRequest(name, current.Target, description, current.WorkspaceId),
            CancellationToken.None).ConfigureAwait(true);
    }

    private void ReplaceProject(ModProject previous, ModProject updated)
    {
        var index = Projects.IndexOf(previous.Name);
        if (index >= 0)
            Projects[index] = updated.Name;

        _projectRecords.Remove(previous.Name);
        _projectRecords[updated.Name] = updated;

        _assetPages.Remove(previous.Name);
        var page = CreateAssetPage(updated);
        _assetPages[updated.Name] = page;
        if (SelectedAssets?.ProjectId == updated.Id)
            SelectedAssets = page;

        NotifyProjectsChanged();
    }

    private async Task RefreshProjectsAsync()
    {
        if (_projectManager is null)
            return;

        IsBusy = true;
        IsProjectLoadFailed = false;
        ProjectStatusMessage = "Loading saved projects…";
        try
        {
            var savedProjects = await _projectManager.ListAsync(CancellationToken.None).ConfigureAwait(true);
            Projects.Clear();
            _projectRecords.Clear();
            _assetPages.Clear();

            foreach (var project in savedProjects)
                AddProject(project);

            ProjectStatusMessage = Projects.Count == 0
                ? "No projects saved yet."
                : $"{Projects.Count} saved project(s).";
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
            NotifyProjectsChanged();
        }
    }

    private static GameTarget IncompleteTarget() =>
        new("minecraft", null, null, new LoaderSelection(LoaderState.Unspecified));

    private void NotifyProjectsChanged()
    {
        OnPropertyChanged(nameof(ProjectCount));
        OnPropertyChanged(nameof(HasNoProjects));
        OnPropertyChanged(nameof(StorageMessage));
    }
}
