using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modnex.Launcher.AssetPipeline;

namespace Modnex.Launcher.ViewModels;

public partial class ProjectAssetsViewModel : ViewModelBase
{
    private readonly Guid projectId;
    private readonly SessionAssetCatalog catalog;
    public string ProjectName { get; }
    public Guid ProjectId => projectId;

    public ProjectAssetsViewModel(string projectName, Guid projectId, SessionAssetCatalog catalog)
    {
        ProjectName = projectName;
        this.projectId = projectId;
        this.catalog = catalog;
    }

    public IReadOnlyList<AssetEntry> Entries => catalog.Get(projectId).Assets;
    public bool HasEntries => Entries.Count > 0;
    public string Summary => $"Asset records · {Entries.Count}    Missing license or credit · " +
        Entries.Count(entry => entry.License is null || entry.Attribution is null);

    [ObservableProperty] private bool isEditing;
    [ObservableProperty] private string? error;
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InsertSampleCommand))]
    private string json = "";

    partial void OnJsonChanged(string value) => Error = null;

    [RelayCommand]
    private void Edit()
    {
        Json = catalog.Get(projectId).ToJson();
        IsEditing = true;
    }

    private bool CanInsertSample() => !HasEntries && (string.IsNullOrWhiteSpace(Json) || Json == AssetManifest.Empty.ToJson());

    [RelayCommand(CanExecute = nameof(CanInsertSample))]
    private void InsertSample() => Json = SessionAssetCatalog.ReadSample().ToJson();

    [RelayCommand]
    private void Cancel()
    {
        Json = "";
        Error = null;
        IsEditing = false;
    }

    [RelayCommand]
    private void Apply()
    {
        try
        {
            var manifest = AssetManifest.Parse(Json);
            catalog.Set(projectId, manifest);
            OnPropertyChanged(nameof(Entries));
            OnPropertyChanged(nameof(HasEntries));
            OnPropertyChanged(nameof(Summary));
            Cancel();
        }
        catch (FormatException error)
        {
            Error = error.Message;
        }
    }
}
