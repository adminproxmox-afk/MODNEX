# UI

- Owner: Vova.
- Current: `MainViewModel` owns navigation and keeps Dashboard, Projects and Games view models per shell. Dashboard observes the session project list and holds the demo brief shared with AI Studio. Games filters the local registry and compares versions per operation. See [UI behavior](../UI_UX.md).
- Dependencies: view models bind to application-facing use cases/contracts; no service logic should move further into XAML or code-behind.
- Next: extract the remaining five sections and verify keyboard focus and service states as they become available.
- Acceptance: requested sections have genuine distinct views, keyboard navigation, narrow-window behavior, and sample states labeled.
