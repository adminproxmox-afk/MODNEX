using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Modnex.Launcher.ViewModels;

public sealed record DemoRevision(int Number, string Text);

/// <summary>Session preview only. No provider request, approval or executable task is created.</summary>
public partial class AiStudioViewModel : ViewModelBase
{
    public ObservableCollection<string> Projects { get; }
    public AiAgentsViewModel Agents { get; }
    public SkillsViewModel Skills { get; }
    public ObservableCollection<DemoRevision> History { get; } = [];
    public bool HasProjects => Projects.Count > 0;

    public AiStudioViewModel(ObservableCollection<string> projects, AiAgentsViewModel agents, SkillsViewModel skills)
    {
        Projects = projects;
        Agents = agents;
        Skills = skills;
        projects.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HasProjects));
            if (Project is not null && !projects.Contains(Project)) Project = null;
        };
        agents.PropertyChanged += (_, _) => Invalidate();
        skills.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(Skills.Selection)) Invalidate();
        };
    }

    [ObservableProperty] private string? project;
    [ObservableProperty] private string? prompt = "Создай мод, добавляющий новую броню с уникальными характеристиками";
    [ObservableProperty] private string? title;
    [ObservableProperty] private string? goal;
    [ObservableProperty] private string? requirements;
    [ObservableProperty] private string? constraints;
    [ObservableProperty] private string? acceptanceCriteria;
    [ObservableProperty] private string? questions;
    [ObservableProperty] private string? answers;
    [ObservableProperty] private string? taskBrief;
    [ObservableProperty] private string? error;

    public string PreviewHeading => TaskBrief is not null
        ? $"Preview · Revision {History[0].Number}"
        : History.Count > 0 ? "Draft changed · Generate a new preview" : "Brief preview";

    protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.PropertyName is nameof(Project) or nameof(Prompt) or nameof(Title) or nameof(Goal)
            or nameof(Requirements) or nameof(Constraints) or nameof(AcceptanceCriteria)
            or nameof(Questions) or nameof(Answers))
            Invalidate();
    }

    private void Invalidate()
    {
        TaskBrief = null;
        Error = null;
        OnPropertyChanged(nameof(PreviewHeading));
    }

    [RelayCommand]
    private void UnassignProject() => Project = null;

    [RelayCommand]
    private void GenerateBrief()
    {
        if (string.IsNullOrWhiteSpace(Prompt))
        {
            Error = "Enter a mod idea to generate a preview.";
            return;
        }

        static string Field(string? value, string fallback = "Unspecified") =>
            string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

        var number = History.Count == 0 ? 1 : History[0].Number + 1;
        var text = $"""
            DEMO BRIEF · Minecraft · Revision {number}
            {GamesViewModel.PlannedTargetLabel}
            Project · {Project ?? "Unassigned"}
            Provider · {Agents.Preferred.Name} (unavailable)
            Sample skills · {Skills.Selection}

            {Field(Title, "Minecraft mod")}
            Idea · {Prompt.Trim()}
            Goal · {Field(Goal, Prompt.Trim())}
            Requirements · {Field(Requirements)}
            User constraints · {Field(Constraints)}
            Acceptance criteria · {Field(AcceptanceCriteria)}
            Questions · {Field(Questions, "None")}
            Answers · {Field(Answers, "None")}

            Local preview only. No workspace or provider is connected.
            Build, test and installation are unavailable.
            """;
        History.Insert(0, new(number, text));
        if (History.Count > 5) History.RemoveAt(5);
        TaskBrief = text;
        OnPropertyChanged(nameof(PreviewHeading));
    }
}
