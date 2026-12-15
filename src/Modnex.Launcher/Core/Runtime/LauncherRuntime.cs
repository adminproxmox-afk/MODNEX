using Modnex.Launcher.Core.Configuration;
using Modnex.Launcher.Core.Contracts;

namespace Modnex.Launcher.Core.Runtime;

/// <summary>Explicit manual composition for the desktop app; add services here when they have real implementations.</summary>
public sealed class LauncherRuntime : IAsyncDisposable
{
    private readonly IApplicationLifecycle _lifecycle;
    private int _stopped;

    private LauncherRuntime(IAppLogger logger, IConfigurationStore configurationStore, LauncherConfiguration configuration, IApplicationLifecycle lifecycle, IProjectManager projectManager)
    {
        Logger = logger;
        ConfigurationStore = configurationStore;
        Configuration = configuration;
        _lifecycle = lifecycle;
        ProjectManager = projectManager;
    }

    public IAppLogger Logger { get; }
    public IConfigurationStore ConfigurationStore { get; }
    public LauncherConfiguration Configuration { get; }
    public IProjectManager ProjectManager { get; }

    public static async Task<LauncherRuntime> StartAsync(IAppLogger logger, IConfigurationStore configurationStore,
        LauncherConfiguration configuration, IProjectManager projectManager, CancellationToken cancellationToken)
    {
        var lifecycle = new LauncherLifecycle(logger);
        await lifecycle.StartAsync(cancellationToken).ConfigureAwait(false);

        logger.Info("MODARA runtime started.", new Dictionary<string, object?>
        {
            ["configurationSchemaVersion"] = configuration.SchemaVersion
        });

        return new LauncherRuntime(logger, configurationStore, configuration, lifecycle, projectManager);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (Interlocked.Exchange(ref _stopped, 1) != 0)
            return;

        try
        {
            await _lifecycle.StopAsync(cancellationToken).ConfigureAwait(false);
            Logger.Info("MODARA runtime stopped.");
        }
        catch (Exception exception)
        {
            Logger.Error("MODARA runtime shutdown failed.", exception);
            throw;
        }
    }

    public async ValueTask DisposeAsync() => await StopAsync(CancellationToken.None).ConfigureAwait(false);

    private sealed class LauncherLifecycle(IAppLogger logger) : IApplicationLifecycle
    {
        private int _started;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Interlocked.Exchange(ref _started, 1) != 0)
                throw new InvalidOperationException("Launcher lifecycle has already started.");

            logger.Info("Launcher lifecycle started.");
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Interlocked.Exchange(ref _started, 0) == 0)
                return Task.CompletedTask;

            logger.Info("Launcher lifecycle stopped.");
            return Task.CompletedTask;
        }
    }
}
