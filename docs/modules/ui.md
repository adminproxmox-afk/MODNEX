# UI

- Owner: Vova.
- Current: Avalonia 12.2.1 `MainWindow` with dark theme and dedicated views/view models for all eight sections. Dashboard and Projects use persistent project metadata; Games shows planned capability state; other pages are illustrative/session content. `MainViewModel` composes page view models. The integrated foundation was reviewed by both owners per Daniil's report.
- Dependencies: view models bind to application-facing use cases/contracts; no service logic should move further into XAML or code-behind.
- Next: owner review, connect only implemented services, remove remaining illustrative counts, and continue loading/error/unavailable, responsive navigation and accessibility work.
- Acceptance: requested sections have genuine distinct views, keyboard navigation, narrow-window behavior, and sample states labeled.
