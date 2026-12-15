using Avalonia;
using Modnex.Launcher.Core.Configuration;
using Modnex.Launcher.Core.Runtime;
using Modnex.Launcher.Infrastructure.Data;
using Modnex.Launcher.Infrastructure.Logging;
using System;

namespace Modnex.Launcher;

sealed class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var logger = new TraceAppLogger();
        LauncherRuntime? runtime = null;

        try
        {
            runtime = LauncherBootstrap.StartRuntimeAsync(logger, CancellationToken.None).GetAwaiter().GetResult();
            LauncherBootstrap.Runtime = runtime;
        }
        catch (Exception exception)
        {
            logger.Error("MODARA startup failed.", exception);
            LauncherBootstrap.StartupError = exception is LauncherConfigurationException configurationException
                ? configurationException.Message
                : exception is LauncherDatabaseException databaseException
                    ? databaseException.Message
                : "MODARA could not start. Check the application diagnostic output and restart.";
        }

        var exitCode = 1;
        try
        {
            exitCode = BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception exception)
        {
            logger.Error("MODARA desktop shell failed.", exception);
        }
        finally
        {
            if (runtime is not null)
            {
                try
                {
                    runtime.StopAsync(CancellationToken.None).GetAwaiter().GetResult();
                }
                catch
                {
                    exitCode = 1;
                }
            }
        }

        return exitCode;
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
