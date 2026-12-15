using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Modnex.Launcher.ViewModels;

public partial class ProjectsViewModel : ViewModelBase
{
    public ObservableCollection<string> Projects { get; } =
        ["Aetherguard Armor", "Village ambience", "Starter workspace"];

    [ObservableProperty] private string? projectName;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? successMessage;

    partial void OnProjectNameChanged(string? value)
    {
        ErrorMessage = null;
        SuccessMessage = null;
    }

    [RelayCommand]
    private void CreateProject()
    {
        var name = ProjectName?.Trim();
        SuccessMessage = null;
        if (string.IsNullOrEmpty(name))
        {
            ErrorMessage = "Enter a project name.";
            return;
        }

        if (Projects.Contains(name, StringComparer.OrdinalIgnoreCase))
        {
            ErrorMessage = "A project with this name already exists.";
            return;
        }

        Projects.Insert(0, name);
        ProjectName = string.Empty;
        SuccessMessage = $"Created “{name}” for this session.";
    }
}
