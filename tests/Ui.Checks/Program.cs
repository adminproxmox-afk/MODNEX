using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Modnex.Launcher;
using Modnex.Launcher.Views;
using Modnex.Launcher.ViewModels;

AppBuilder.Configure<App>().UseSkia().WithInterFont()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .SetupWithoutStarting();

foreach (var (width, height) in new[] { (1280, 820), (900, 620) })
{
    var vm = new MainViewModel();
    var window = new MainWindow { DataContext = vm, Width = width, Height = height };
    window.Show();
    var checks = 0;

    void Pump()
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    IEnumerable<T> Visible<T>() where T : Control =>
        window.GetVisualDescendants().OfType<T>().Where(c => c.IsEffectivelyVisible);

    bool Shows(string text) => Visible<TextBlock>().Any(c => c.Text == text);

    void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException($"{width} × {height}, {vm.CurrentPage} · {message}");
        checks++;
    }

    void Click(Control control)
    {
        control.BringIntoView();
        Pump();
        var center = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
        window.MouseMove(center);
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Pump();
    }

    void Press(string label) => Click(Visible<Button>().First(button => button.Content as string == label));

    void Type(string text)
    {
        var input = Visible<TextBox>().First();
        input.Focus();
        input.SelectAll();
        window.KeyTextInput(text);
        Pump();
    }

    Pump();
    var sidebar = window.FindControl<Border>("Sidebar")!;
    Check(sidebar.Bounds.Width == (width < 1050 ? 80 : 232), "Responsive navigation");
    Check(Shows("Recent activity"), "Dashboard default");
    Type("Cloud garden");
    Press("Open AI Studio  →");
    Check(vm.IsStudio && Visible<TextBox>().First().Text == "Cloud garden", "Shared idea");
    Check(Shows("No revisions in this session."), "Empty history");
    Type("   ");
    Press("Generate demo brief");
    Check(Shows("Enter a mod idea to generate a preview.") && vm.StudioPage.History.Count == 0, "Empty idea");
    Type("Cloud garden");
    Press("Generate demo brief");
    var original = vm.StudioPage.History.Single();
    Check(original.Text.Contains("Cloud garden") && original.Text.Contains(GamesViewModel.PlannedTargetLabel), "Preview");
    Press("Dashboard");
    Check(Shows(original.Text) && Shows("Generated a demo brief"), "Dashboard brief and activity");
    Press("AI Studio");
    Visible<Expander>().First().IsExpanded = true;
    Pump();
    Visible<TextBox>().Skip(1).First().Text = "Sky";
    Pump();
    Check(vm.StudioPage.Title == "Sky" && vm.StudioPage.TaskBrief is null, "Edit invalidates preview");
    Press("Update preview");
    Check(vm.StudioPage.TaskBrief!.Contains("Sky") && !original.Text.Contains("Sky"), "Independent revisions");
    Press("AI Agents");
    Check(Visible<TextBlock>().Count(c => c.Text == "Unavailable") == 3, "Provider states");
    Click(Visible<Button>().Where(c => c.Content as string == "Use in preview").ElementAt(1));
    Check(vm.AgentsPage.Preferred.Name == "Claude Code" && vm.StudioPage.TaskBrief is null, "Provider preference");
    Press("Skills");
    Type("nonsense");
    Check(Shows("No skills match your search."), "No matching skills");
    Type(" PaLetTe ");
    Click(Visible<CheckBox>().Single());
    Check(vm.SkillsPage.Selection == "Texturing", "Select a filtered sample");
    Press("Open studio →");
    Press("Generate demo brief");
    Check(vm.StudioPage.TaskBrief!.Contains("Texturing") && vm.StudioPage.TaskBrief.Contains("Claude Code"), "Context");
    Press("Settings");
    Click(Visible<CheckBox>().First());
    Click(Visible<CheckBox>().Last());
    Check(sidebar.Bounds.Width == 80 && !vm.SettingsPage.ShowActivity, "Preferences");
    Press("Dashboard");
    Check(!Shows("Recent activity"), "Hide activity");
    Press("Settings");
    Press("Restore preference defaults");
    Check(vm.SettingsPage.ShowActivity && vm.AgentsPage.Preferred.Name == "Codex" &&
          sidebar.Bounds.Width == (width < 1050 ? 80 : 232), "Restore preferences");
    window.KeyPressQwerty(PhysicalKey.Digit8, RawInputModifiers.Control);
    window.KeyReleaseQwerty(PhysicalKey.Digit8, RawInputModifiers.Control);
    Pump();
    Check(vm.IsDocumentation, "Ctrl+8");
    Check(vm.DocumentationPage.Results.All(topic => topic.Text.StartsWith('#')), "Embedded offline guides");
    Type("nonsense");
    Check(Shows("No guides match your search."), "No matching guides");
    Type("Forge");
    Press("Open Games →");
    Check(vm.IsGames && Shows("Minecraft"), "Guide shortcut");
    Press("Create project");
    Type("Test project");
    Press("Create project");
    Press("AI Studio");
    var projects = Visible<ComboBox>().Single();
    projects.SelectedItem = "Test project";
    Pump();
    Check(vm.StudioPage.Project == "Test project", "New project available in Studio");
    Press("Unassign");
    Check(vm.StudioPage.Project is null && projects.SelectedItem is null, "Remove context without deleting project");
    projects.SelectedItem = "Test project";
    Pump();
    for (var i = 0; i < 6; i++) vm.StudioPage.GenerateBriefCommand.Execute(null);
    Check(vm.StudioPage.History.Count == 5 && vm.StudioPage.History[0].Number == 9 &&
          vm.StudioPage.TaskBrief!.Contains("Test project"), "Revision limit and project");
    vm.ProjectsPage.Projects.Clear();
    Pump();
    Check(vm.StudioPage.Project is null && vm.StudioPage.TaskBrief is null && !projects.IsEnabled, "Removed project");
    var nav = Visible<Button>().Where(b => b.Classes.Contains("nav")).ToList();
    Check(nav.Count == 8 && nav[0].Focus(), "Keyboard focus on sidebar");
    window.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.None);
    window.KeyReleaseQwerty(PhysicalKey.Tab, RawInputModifiers.None);
    Pump();
    Check(nav[1].IsFocused, "Tab to next page");
    window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
    window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
    Pump();
    Check(vm.IsGames && nav[1].Classes.Contains("active"), "Activate navigation with Enter");
    window.Width = width < 1050 ? 1280 : 900;
    Pump();
    Check(sidebar.Bounds.Width == (width < 1050 ? 232 : 80), "Resize");
    window.Close();
    Console.WriteLine($"Passed {checks} UI checks at {width} × {height}.");
}
