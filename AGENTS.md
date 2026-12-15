# MODARA contributor instructions

## Before each task

1. Read this file.
2. Identify the human developer for the task. If the user has not specified one, do not infer it from Codex usage or assign authorship; ask only if ownership is needed to proceed. For an explicitly unassigned coordination task, record the author as unconfirmed.
3. Read `docs/team/<developer>/PROFILE.md` and `TASKS.md` when a developer is identified.
4. Read the relevant `docs/modules/*.md` note and shared contract/integration docs.
5. Inspect the current code and dependencies before editing; do not duplicate existing components.

## After each task

1. Review the diff for correctness, scope, generated files and attribution.
2. Run relevant build/tests and report exact outcomes; do not claim checks that were not run.
3. Update the responsible developer's `TASKS.md`, `WORKLOG.md`, and add an `entries/YYYY-MM-DD-task-name.md` record. If the human author is unknown, use the unassigned coordination log and state that attribution is unconfirmed.
4. Update shared docs/ADRs when contracts, architecture, security or behavior changes.
5. Summarize changed files, checks, unresolved work, and blockers.

## Boundaries

- Daniil owns Core, Project, Workspace, AI, Skills, Security and Data internals.
- Vova owns UI, Game Systems, Minecraft, Mod Pipeline and Asset Pipeline internals.
- Shared contracts and cross-owner changes require both owners' review before marking complete.
- Codex is a tool, not a team member or author. Never commit attribution on behalf of a person.
- Stubs and demo content must remain explicitly labeled; never report them as working integrations.
- Do not make broad architecture changes or introduce dependencies without recording the reason and coordination impact.
