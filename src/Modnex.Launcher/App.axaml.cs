using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Modnex.Launcher.ViewModels;
using Modnex.Launcher.Views;

namespace Modnex.Launcher;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (LauncherBootstrap.Runtime is { } runtime)
            {
                desktop.MainWindow = new MainWindow
                {
                    DataContext = new MainViewModel(runtime.Configuration, runtime.ProjectManager),
                };
            }
            else
            {
                desktop.MainWindow = new StartupErrorWindow
                {
                    DataContext = new StartupErrorViewModel(
                        LauncherBootstrap.StartupError ?? "MODARA runtime initialization failed."),
                };
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
