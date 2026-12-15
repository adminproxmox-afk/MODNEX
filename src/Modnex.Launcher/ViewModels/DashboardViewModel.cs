using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Modnex.Launcher.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly ObservableCollection<string> projects;

    public DashboardViewModel(ObservableCollection<string> projects, string gameName)
    {
        this.projects = projects;
        GameName = gameName;
        projects.CollectionChanged += OnProjectsChanged;
    }

    public string GameName { get; }
    public int ProjectCount => projects.Count;
    public IEnumerable<string> RecentProjects => projects.Take(3);
    public ObservableCollection<string> Activity { get; } = ["Loaded demo projects"];

    [ObservableProperty] private string prompt = "Создай мод, добавляющий новую броню с уникальными характеристиками";
    [ObservableProperty] private string? taskBrief;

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

    [RelayCommand]
    private void GenerateBrief()
    {
        var idea = string.IsNullOrWhiteSpace(Prompt) ? "(no idea provided)" : Prompt.Trim();
        TaskBrief = $"""
            DEMO BRIEF · Minecraft
            {GamesViewModel.PlannedTargetLabel}

            Goal
            {idea}

            Scope
            • Define the mod's behavior and acceptance criteria
            • Check compatibility with the planned target
            • Document assets, recipes, balance and validation needs

            Constraints
            This demo generates a local preview only. Game operations are unavailable.

            Selected provider
            Codex · unavailable (integration in development)
            """;
        RecordActivity("Generated a demo brief");
    }
}
