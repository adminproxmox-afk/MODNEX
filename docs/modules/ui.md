# UI

- Owner: Vova.
- Current: one Avalonia 12.2.1 `MainWindow` with dark theme, sidebar and navigation labels. Most sections have illustrative/sample content; commands live in a single `MainViewModel`.
- Dependencies: view models bind to application-facing use cases/contracts; no service logic should move further into XAML or code-behind.
- Next: split pages and view models, remove fake fixed counts, add loading/empty/error/unavailable states, responsive navigation and accessibility/focus checks.
- Acceptance: requested sections have genuine distinct views, keyboard navigation, narrow-window behavior, and sample states labeled.
