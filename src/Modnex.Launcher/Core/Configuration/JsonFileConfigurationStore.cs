using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.Core.Configuration;

public sealed class LauncherConfigurationException(string userMessage, Exception? innerException = null)
    : Exception(userMessage, innerException);

public sealed class JsonFileConfigurationStore : IConfigurationStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    private readonly string _settingsPath;
    private readonly IAppLogger _logger;

    public JsonFileConfigurationStore(IAppLogger logger, string? settingsPath = null)
    {
        _logger = logger;
        _settingsPath = settingsPath ?? GetDefaultSettingsPath();
    }

    public async Task<LauncherConfiguration> LoadAsync(CancellationToken cancellationToken)
    {
        string json;
        try
        {
            json = await File.ReadAllTextAsync(_settingsPath, cancellationToken).ConfigureAwait(false);
        }
        catch (FileNotFoundException)
        {
            _logger.Info("No settings file found; using defaults.");
            return LauncherConfiguration.CreateDefault();
        }
        catch (DirectoryNotFoundException)
        {
            _logger.Info("No settings file found; using defaults.");
            return LauncherConfiguration.CreateDefault();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.Error("Launcher settings could not be read.", exception);
            throw new LauncherConfigurationException(
                "MODARA could not read its settings. Check access to the local settings folder and restart.", exception);
        }

        LauncherConfiguration? configuration;
        try
        {
            configuration = JsonSerializer.Deserialize<LauncherConfiguration>(json, JsonOptions);
        }
        catch (JsonException exception)
        {
            _logger.Error("Launcher settings contain invalid JSON.", exception);
            throw new LauncherConfigurationException(
                "MODARA settings are invalid. Correct or remove the settings file, then restart.", exception);
        }

        if (configuration is null)
            throw new LauncherConfigurationException("MODARA settings are empty. Correct or remove the settings file, then restart.");

        var validationErrors = configuration.Validate();
        if (validationErrors.Count > 0)
        {
            _logger.Warning("Launcher settings failed validation.", new Dictionary<string, object?>
            {
                ["errorCodes"] = string.Join(",", validationErrors)
            });
            throw new LauncherConfigurationException(
                $"MODARA settings are unsupported or invalid ({string.Join(", ", validationErrors)}). Correct or remove the settings file, then restart.");
        }

        _logger.Info("Launcher settings loaded.");
        return configuration;
    }

    public async Task SaveAsync(LauncherConfiguration configuration, CancellationToken cancellationToken)
    {
        var validationErrors = configuration.Validate();
        if (validationErrors.Count > 0)
            throw new LauncherConfigurationException($"Settings were not saved because validation failed: {string.Join(", ", validationErrors)}.");

        var directory = Path.GetDirectoryName(_settingsPath)
            ?? throw new LauncherConfigurationException("The local settings location is invalid.");
        var temporaryPath = Path.Combine(directory, $"settings.{Guid.NewGuid():N}.tmp");

        try
        {
            Directory.CreateDirectory(directory);
            var json = JsonSerializer.Serialize(configuration, JsonOptions);
            await File.WriteAllTextAsync(temporaryPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), cancellationToken)
                .ConfigureAwait(false);
            File.Move(temporaryPath, _settingsPath, overwrite: true);
            _logger.Info("Launcher settings saved.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.Error("Launcher settings could not be saved.", exception);
            throw new LauncherConfigurationException("MODARA could not save settings. Check access to the local settings folder.", exception);
        }
        finally
        {
            try
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                _logger.Warning("Temporary settings file could not be removed.");
            }
        }
    }

    public static string GetDefaultSettingsPath()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localAppData))
            localAppData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        if (string.IsNullOrWhiteSpace(localAppData))
            throw new InvalidOperationException("A local application data folder could not be determined.");

        return Path.Combine(localAppData, "MODARA", "settings.json");
    }
}
