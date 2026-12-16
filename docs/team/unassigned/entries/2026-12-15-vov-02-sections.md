# Dedicated launcher sections

- Author: unconfirmed.
- Date: 2026-12-15
- Tasks: VOV-02 and UI-01, DONE for the UI scope.
- Changes: [eight section views](../../../../src/Modnex.Launcher/Views), [session view models](../../../../src/Modnex.Launcher/ViewModels), shell navigation, shared styles, embedded guides, solution, [test project](../../../../tests/Ui.Checks/Program.cs), [UI guide](../../../UI_UX.md) and task boards.
- Decisions: Dashboard and AI Studio share one editable local draft and the last five previews. Choosing a provider and sample skill topics only changes preview text. Settings last for one window. Documentation includes four local Markdown guides.
- Dependencies: Avalonia.Headless 12.2.1 matches the launcher version and runs keyboard, pointer and layout checks in the test project only. No new application packages or shared contract changes.
- Verification: temporary .NET SDK 10.0.203. `dotnet build Modnex.slnx -c Release --no-restore --nologo -p:BaseOutputPath=bin/Vov02/` succeeded with 0 errors and 0 warnings. Separate output preserved the earlier running sessions. The Release binaries passed 62 game registry checks, 58 asset checks and 29 UI checks each at 1280×820 and 900×620. UI checks include focus, keyboard shortcuts, navigation, context changes, history limits, settings and embedded guides.
- Additional regression check: the external Avalonia.Headless harness passed 46 checks per window size, including project creation, the asset editor and game version comparison.
- Separate work: provider integration, real skills, persistence, approvals, workspace access and agent runs remain unavailable. The UI uses sample data and has no execution permissions.
