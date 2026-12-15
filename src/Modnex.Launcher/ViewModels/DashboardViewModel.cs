using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace Modnex.Launcher.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly ObservableCollection<string> projects;

    public DashboardViewModel(AiStudioViewModel studio, SettingsViewModel settings, string gameName)
    {
        Studio = studio;
        Settings = settings;
        projects = studio.Projects;
        GameName = gameName;
        projects.CollectionChanged += OnProjectsChanged;
        studio.History.CollectionChanged += (_, change) =>
        {
            if (change.Action == NotifyCollectionChangedAction.Add)
                RecordActivity("Generated a demo brief");
        };
    }

    public AiStudioViewModel Studio { get; }
    public SettingsViewModel Settings { get; }
    public string GameName { get; }
    public int ProjectCount => projects.Count;
    public IEnumerable<string> RecentProjects => projects.Take(3);
    public ObservableCollection<string> Activity { get; } = ["Loaded demo projects"];

    private void OnProjectsChanged(object? sender, NotifyCollectionChangedEventArgs change)
    {
        OnPropertyChanged(nameof(ProjectCount));
        OnPropertyChanged(nameof(RecentProjects));
        if (change.Action == NotifyCollectionChangedAction.Add)
        {
            RecordActivity($"Created demo project “{change.NewItems![0]}”");
        }
    }

    private void RecordActivity(string message)
    {
        Activity.Insert(0, message);
        if (Activity.Count > 3)
            Activity.RemoveAt(3);
    }
}
