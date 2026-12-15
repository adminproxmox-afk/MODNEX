using Modnex.Launcher.Core.Runtime;
using Modnex.Launcher.Core.Configuration;
using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.Core.Projects;
using Modnex.Launcher.Infrastructure.Data;

namespace Modnex.Launcher;

/// <summary>Application composition root and startup handoff from Program to Avalonia.</summary>
internal static class LauncherBootstrap
{
    public static LauncherRuntime? Runtime { get; set; }
    public static string? StartupError { get; set; }

    public static async Task<LauncherRuntime> StartRuntimeAsync(IAppLogger logger, CancellationToken cancellationToken)
    {
        var configurationStore = new JsonFileConfigurationStore(logger);
        var configuration = await configurationStore.LoadAsync(cancellationToken).ConfigureAwait(false);
        var database = new SqliteDatabase(SqliteDatabase.GetDefaultDatabasePath(), logger);
        database.Initialize(cancellationToken);
        var projectManager = new ProjectManager(new SqliteProjectRepository(database));
        return await LauncherRuntime.StartAsync(logger, configurationStore, configuration, projectManager, cancellationToken)
            .ConfigureAwait(false);
    }
}
