using Avalonia.Controls;
using System.ComponentModel;
using Modnex.Launcher.ViewModels;

namespace Modnex.Launcher.Views;

public partial class MainWindow : Window
{
    private MainViewModel? shell;

    public MainWindow()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (shell is not null) shell.PropertyChanged -= OnShellChanged;
            shell = DataContext as MainViewModel;
            if (shell is null) return;
            shell.PropertyChanged += OnShellChanged;
            shell.SettingsPage.NarrowWindow = Width < 1050;
        };
        SizeChanged += (_, args) =>
        {
            if (shell is not null) shell.SettingsPage.NarrowWindow = args.NewSize.Width < 1050;
        };
    }

    private void OnShellChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(MainViewModel.CurrentPage))
            PageScroll.Offset = default;
    }
}
