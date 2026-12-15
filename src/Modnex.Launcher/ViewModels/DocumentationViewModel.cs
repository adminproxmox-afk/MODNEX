using CommunityToolkit.Mvvm.ComponentModel;

namespace Modnex.Launcher.ViewModels;

public sealed record GuideTopic(string Title, string Summary, string Page, string FileName)
{
    public string Text
    {
        get
        {
            using var stream = typeof(GuideTopic).Assembly.GetManifestResourceStream($"guide.{FileName}");
            if (stream is null) return "This guide is unavailable in this build.";
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }
    }
}

public partial class DocumentationViewModel : ViewModelBase
{
    private readonly GuideTopic[] topics =
    [
        new("Draft a mod idea", "Choose a project, add requirements and generate a local brief. Review recent revisions in AI Studio.", "AI Studio", "UI_UX.md"),
        new("Check game compatibility", "Compare Minecraft and Forge versions. Build, test and install have separate support reports.", "Games", "MOD_PIPELINE.md"),
        new("Record asset sources", "Open Assets on a project to review licenses, credits and transformation history.", "Projects", "asset-pipeline.md"),
        new("Understand permissions", "Read how workspace access, provider requests and approvals are designed to work.", "AI Agents", "SECURITY.md")
    ];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Results))]
    [NotifyPropertyChangedFor(nameof(HasResults))]
    private string? search;

    public IEnumerable<GuideTopic> Results => topics.Where(topic =>
        $"{topic.Title} {topic.Summary} {topic.FileName} {topic.Page}".Contains(Search?.Trim() ?? "", StringComparison.OrdinalIgnoreCase));
    public bool HasResults => Results.Any();
}
