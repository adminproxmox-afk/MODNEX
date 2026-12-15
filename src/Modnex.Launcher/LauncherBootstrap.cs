using Modnex.Launcher.Core.Runtime;

namespace Modnex.Launcher;

/// <summary>Startup handoff from Program (pre-UI) to Avalonia's Application composition root.</summary>
internal static class LauncherBootstrap
{
    public static LauncherRuntime? Runtime { get; set; }
    public static string? StartupError { get; set; }
}
