using Modnex.Launcher.Core.Configuration;
using Modnex.Launcher.Core.Contracts;
using Xunit;

namespace Modnex.Launcher.Tests;

public sealed class ConfigurationTests
{
    [Fact]
    public void DefaultConfigurationIsValid()
    {
        var configuration = LauncherConfiguration.CreateDefault(Path.GetFullPath(Path.Combine(Path.GetTempPath(), "MODARA", "Projects")));

        Assert.Empty(configuration.Validate());
        Assert.Equal(LauncherConfiguration.CurrentSchemaVersion, configuration.SchemaVersion);
        Assert.Equal("en", configuration.PreferredLanguage);
        Assert.Equal("dark", configuration.Theme);
    }

    [Fact]
    public void InvalidConfigurationReturnsSafeValidationCodes()
    {
        var configuration = new LauncherConfiguration(99, "relative-folder", "fr", "neon");

        var errors = configuration.Validate();

        Assert.Contains("unsupported_schema_version", errors);
        Assert.Contains("projects_root_must_be_absolute", errors);
        Assert.Contains("unsupported_language", errors);
        Assert.Contains("unsupported_theme", errors);
        Assert.DoesNotContain("relative-folder", string.Join(" ", errors));
    }

    [Fact]
    public async Task ConfigurationStoreRoundTripsValidatedSettings()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var settingsPath = Path.Combine(root, "settings.json");
            var store = new JsonFileConfigurationStore(new TestLogger(), settingsPath);
            var configuration = LauncherConfiguration.CreateDefault(Path.Combine(root, "Projects"));

            await store.SaveAsync(configuration, TestContext.Current.CancellationToken);
            var loaded = await store.LoadAsync(TestContext.Current.CancellationToken);

            Assert.Equal(configuration, loaded);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Fact]
    public async Task InvalidSettingsAreSurfacedInsteadOfSilentlyReplaced()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var settingsPath = Path.Combine(root, "settings.json");
            await File.WriteAllTextAsync(settingsPath, "{ invalid json }", TestContext.Current.CancellationToken);
            var store = new JsonFileConfigurationStore(new TestLogger(), settingsPath);

            var exception = await Assert.ThrowsAsync<LauncherConfigurationException>(
                () => store.LoadAsync(TestContext.Current.CancellationToken));

            Assert.Contains("settings are invalid", exception.Message, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "MODARA-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private sealed class TestLogger : IAppLogger
    {
        public void Info(string message, IReadOnlyDictionary<string, object?>? properties = null) { }
        public void Warning(string message, IReadOnlyDictionary<string, object?>? properties = null) { }
        public void Error(string message, Exception? exception = null, IReadOnlyDictionary<string, object?>? properties = null) { }
    }
}
