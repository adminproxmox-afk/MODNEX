# Session project creation and demo game filtering

- Author: unconfirmed.
- Date: 2026-12-15
- Tasks: VOV-02 / UI-01, in progress.
- Goal: make demo project creation reliable and filter the Minecraft entry.
- Changes: extracted Projects and Games from MainWindow into separate views and view models. MainViewModel holds both page instances. Dashboard shares the project collection. Updated README, UI notes, task boards and the unassigned log.
- Decisions: project names are trimmed and compared with ordinal case-insensitive matching. Demo data stays in memory. Games filters the existing sample entry.
- Build: `dotnet build Modnex.slnx --nologo --no-restore` with temporary SDK 10.0.203 succeeded with 0 warnings and 0 errors.
- Checks: ran a temporary Avalonia.Headless 12.2.1 harness outside the repository using `dotnet run --project Check.csproj --no-restore`. All 15 checks passed at both 1280×820 and 900×620. Coverage included keyboard and button submission, duplicates, empty input, Cyrillic, Dashboard synchronization, search, empty states and navigation.
- Remaining: six sections still use inline shell content. Persistence, game detection and the Minecraft target decision are separate tasks.
