using CommunityToolkit.Mvvm.ComponentModel;

namespace Modnex.Launcher.ViewModels;

public partial class SampleSkill(string name, string scope) : ViewModelBase
{
    public string Name { get; } = name;
    public string Scope { get; } = scope;
    [ObservableProperty] private bool included;
}

public partial class SkillsViewModel : ViewModelBase
{
    private readonly SampleSkill[] samples =
    [
        new("Game Modding", "Define mechanics, recipes and gameplay rules."),
        new("Game Engine Knowledge", "Identify version and loader constraints."),
        new("3D Modeling", "Plan model geometry and scale."),
        new("Texturing", "Specify palettes, resolution and transparency."),
        new("Animation", "Describe poses, events and timing."),
        new("Sound Design", "List sound cues and playback conditions."),
        new("Build & Testing", "Plan build steps and acceptance checks.")
    ];

    public SkillsViewModel()
    {
        foreach (var sample in samples)
            sample.PropertyChanged += (_, _) => OnPropertyChanged(nameof(Selection));
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Results))]
    [NotifyPropertyChangedFor(nameof(HasResults))]
    private string? search;

    public IEnumerable<SampleSkill> Results => samples.Where(item =>
        $"{item.Name} {item.Scope}".Contains(Search?.Trim() ?? "", StringComparison.OrdinalIgnoreCase));
    public bool HasResults => Results.Any();
    public string Selection => samples.Any(s => s.Included)
        ? string.Join(", ", samples.Where(s => s.Included).Select(s => s.Name)) : "None";
}
