using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Modnex.Launcher.ViewModels;

public sealed record ProviderOption(string Name, string Details);

public partial class AiAgentsViewModel : ViewModelBase
{
    public IReadOnlyList<ProviderOption> Providers { get; } =
    [
        new("Codex", "The launcher has no Codex connection or execution adapter."),
        new("Claude Code", "Authentication and the command interface are unavailable."),
        new("Local Models", "Model discovery and local inference are unavailable.")
    ];

    private ProviderOption preferred;
    public ProviderOption Preferred
    {
        get => preferred;
        set
        {
            if (Providers.Contains(value)) SetProperty(ref preferred, value);
        }
    }

    public AiAgentsViewModel() => preferred = Providers[0];

    [RelayCommand]
    private void Prefer(ProviderOption option) => Preferred = option;
}
