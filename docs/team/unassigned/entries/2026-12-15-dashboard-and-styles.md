# Dashboard and shared styles

- Author: unconfirmed.
- Date: 2026-12-15
- Tasks: VOV-02 / UI-01, in progress.
- Goal: give Dashboard a dedicated page and unify navigation, cards and buttons.
- Changes: added DashboardView and DashboardViewModel, shared styles in Styles/Controls.axaml and resources in App.axaml. Updated MainWindow, MainViewModel, ProjectsView, GamesView and the related UI, architecture, module and team notes.
- Decisions: show three recent projects and three activity entries, share the demo brief with AI Studio and collapse the sidebar below 1050 logical pixels.
- Build: `dotnet build Modnex.slnx --nologo --no-restore` with temporary SDK 10.0.203 succeeded with 0 warnings and 0 errors.
- Checks: `dotnet run --project Check.csproj --no-restore` in the external Avalonia.Headless harness passed 29 checks at each of 1280×820 and 900×620. Inspected both Skia renders. The harness reported CS0618 for its screenshot save overload.
- Launch: the desktop process opened the MODARA window and reported that it was responding. The desktop capture tool could not resolve the window owner, so visual verification used the headless renders.
- Remaining: AI Studio, AI Agents, Skills, Settings and Documentation use inline shell content. The brief remains a local demonstration.
