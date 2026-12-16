# Architecture

## Current shape

The repository currently contains one Avalonia executable with dedicated views and view models for Dashboard, Games, Projects, AI Studio, AI Agents, Skills, Settings, and Documentation. `Program` invokes `LauncherBootstrap`, which is the composition root; it loads configuration, initializes the local SQLite schema, constructs `ProjectManager`, and starts `LauncherRuntime`. The Dashboard and Projects page use persisted project metadata. Games queries a local capability catalog, but the Minecraft entry reports only a planned target. Asset manifests and most non-project pages remain local/demo data. There is no provider integration. Composition is explicit/manual while the service graph is small; logging currently writes to configured `System.Diagnostics.Trace` listeners.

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

## Approved contract flow

UI command → Project Manager returns project metadata/target → Workspace Manager binds an optional user-selected root → adapter reports capability for exact target and operation → Prompt Engine creates a draft → user approves a versioned brief/context snapshot → Agent Manager verifies snapshot/workspace and creates a run → provider emits typed events/tool requests → Security validates, approves and executes each request → Build/Test/Install run as separate operations with artifact hashes and rollback evidence.

Contracts for this flow are in `Core/Contracts`. Each stage returns typed outcomes and accepts cancellation. No provider output is trusted as a command or path. The registry and sample fixture are not connected to launcher build/test/install operations.

## Growth path

First separate Core/Application/Infrastructure only when persistence/provider work begins. Keep the Avalonia app as composition root. Add a process boundary for untrusted tools if threat analysis requires it; do not use microservices for local desktop modules.
