# UI

- Owner: Vova.
- Current: `MainViewModel` owns navigation and eight section view models per window. Dashboard observes Projects and shares the AI Studio draft. AI Agents and Skills supply preview labels, Settings changes session preferences, and Documentation includes four offline guides. Games compares versions per operation. See [UI behavior](../UI_UX.md).
- Dependencies: view models bind to application-facing use cases/contracts; no service logic should move further into XAML or code-behind.
- Projects includes a dedicated asset metadata view for each session project. The [asset pipeline](asset-pipeline.md) validates changes before applying them.
- Checks: [headless UI checks](../../tests/Ui.Checks/Program.cs) cover the eight sections, keyboard controls and responsive layout. Service integration, approvals and persistence remain separate tasks.
- Acceptance: requested sections have genuine distinct views, keyboard navigation, narrow-window behavior, and sample states labeled.
