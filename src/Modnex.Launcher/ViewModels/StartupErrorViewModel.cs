namespace Modnex.Launcher.ViewModels;

public sealed class StartupErrorViewModel(string message)
{
    public string Message { get; } = message;
}
