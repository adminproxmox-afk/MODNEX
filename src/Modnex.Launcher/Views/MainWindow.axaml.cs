using Avalonia.Controls;

namespace Modnex.Launcher.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        SizeChanged += (_, args) => Sidebar.Classes.Set("compact", args.NewSize.Width < 1050);
    }
}
