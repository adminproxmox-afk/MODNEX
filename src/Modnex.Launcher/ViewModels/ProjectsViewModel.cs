using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.AssetPipeline;

namespace Modnex.Launcher.ViewModels;

public partial class ProjectsViewModel : ViewModelBase
{
    private readonly SessionAssetCatalog catalog = new();
    private readonly Dictionary<string, ProjectAssetsViewModel> assetPages = new(StringComparer.OrdinalIgnoreCase);

    public ObservableCollection<string> Projects { get; } =
        ["Aetherguard Armor", "Village ambience", "Starter workspace"];

    public ProjectsViewModel()
    {
        foreach (var name in Projects)
            RegisterAssets(name, name == "Aetherguard Armor" ? SessionAssetCatalog.ReadSample() : AssetManifest.Empty);
    }

    private void RegisterAssets(string name, AssetManifest manifest)
    {
        var id = Guid.NewGuid();
        catalog.Set(id, manifest);
        assetPages[name] = new ProjectAssetsViewModel(name, id, catalog);
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowingAssets))]
    private ProjectAssetsViewModel? selectedAssets;
    public bool ShowingAssets => SelectedAssets is not null;

    [RelayCommand]
    private void OpenAssets(string name)
    {
        if (Projects.Contains(name) && assetPages.TryGetValue(name, out var page))
            SelectedAssets = page;
    }

    [RelayCommand]
    private void CloseAssets() => SelectedAssets = null;

    [ObservableProperty] private string? projectName;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? successMessage;

    partial void OnProjectNameChanged(string? value)
    {
        ErrorMessage = null;
        SuccessMessage = null;
    }

    [RelayCommand]
    private void CreateProject()
    {
        var name = ProjectName?.Trim();
        SuccessMessage = null;
        if (string.IsNullOrEmpty(name))
        {
            ErrorMessage = "Enter a project name.";
            return;
        }

        if (Projects.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            ErrorMessage = "A project with this name already exists.";
            return;
        }

        RegisterAssets(name, AssetManifest.Empty);
        Projects.Insert(0, name);
        ProjectName = string.Empty;
        SuccessMessage = $"Created “{name}” for this session.";
    }
}
