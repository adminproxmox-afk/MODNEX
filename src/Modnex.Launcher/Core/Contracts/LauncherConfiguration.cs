namespace Modnex.Launcher.Core.Contracts;

public sealed record LauncherConfiguration(
    int SchemaVersion,
    string ProjectsRoot,
    string PreferredLanguage,
    string Theme)
{
    public const int CurrentSchemaVersion = 1;

    public static LauncherConfiguration CreateDefault(string? projectsRoot = null)
    {
        if (string.IsNullOrWhiteSpace(projectsRoot))
        {
            var basePath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (string.IsNullOrWhiteSpace(basePath))
                basePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            if (string.IsNullOrWhiteSpace(basePath))
                throw new InvalidOperationException("A local application folder could not be determined.");

            projectsRoot = Path.Combine(basePath, "MODARA", "Projects");
        }

        return new LauncherConfiguration(CurrentSchemaVersion, projectsRoot, "en", "dark");
    }

    /// <summary>Returns safe validation codes; messages never echo user paths or other configuration values.</summary>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (SchemaVersion != CurrentSchemaVersion)
            errors.Add("unsupported_schema_version");
        if (string.IsNullOrWhiteSpace(ProjectsRoot) || !Path.IsPathFullyQualified(ProjectsRoot))
            errors.Add("projects_root_must_be_absolute");
        if (!string.Equals(PreferredLanguage, "en", StringComparison.OrdinalIgnoreCase))
            errors.Add("unsupported_language");
        if (!string.Equals(Theme, "dark", StringComparison.OrdinalIgnoreCase))
            errors.Add("unsupported_theme");

        return errors;
    }
}
