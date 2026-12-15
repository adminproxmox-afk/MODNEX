# Architecture

## Current shape

The launcher is one Avalonia executable. `Views/MainWindow.axaml` renders navigation and hosts eight dedicated section views. `MainViewModel` composes one view model per section per window. `AiStudioViewModel` owns the demonstration draft shared with Dashboard, listens to the project collection and invalidates previews when the selected provider or sample topics change. Preferences and revisions stay in memory. No database, service container, domain/application project split, or logging backend exists yet.

## Target boundaries

Keep a modular monolith with inward dependencies:

```text
Avalonia Views → Presentation/ViewModels → Application use cases
                                      ↘ Core contracts + domain types
Infrastructure (SQLite, files, providers) → Core/Application contracts
```

- **Launcher Core:** application orchestration and lifecycle.
- **Game Registry:** game metadata and capability discovery; adapters own game-specific rules.
- **Project Manager:** project lifecycle and persistence.
- **AI Agent Manager / Providers:** provider discovery and run lifecycle, isolated from UI.
- **Prompt Engine:** converts user intent plus verified game context into a reviewable brief.
- **Skills Manager:** versioned, scoped instructions and tools.
- **Workspace Manager:** path policy and managed project contents.
- **Tool Execution:** policy gate for processes and file operations.
- **Mod Builder/Tester/Installer:** adapter-specific operations with captured results and approvals.
- **Local Database:** migrations and repositories; domain behavior does not depend on SQLite APIs.

Add an interface only at a real replacement, security, or test boundary. Avoid a generic plugin framework before there are multiple concrete implementations.

## Proposed run flow

UI command → use case validates project/game/provider → adapter reports per-operation capabilities → prompt engine creates preview → user approves the revision → manager validates the binding → provider requests actions → application checks policy and executes approved actions → events/artifacts are recorded → builder/tester report evidence → installer asks explicit confirmation.

Each stage returns typed outcomes and cancellation/errors. Long-running work must be asynchronous and cancellable. No provider output is trusted as a command or path.

## Growth path

First separate Core/Application/Infrastructure only when persistence/provider work begins. Keep the Avalonia app as composition root. Add a process boundary for untrusted tools if threat analysis requires it; do not use microservices for local desktop modules.
