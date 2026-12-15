# Development rules

1. Every module has one primary owner; see [TEAM](TEAM.md) and [MODULES](MODULES.md).
2. The owner chooses internal implementation details while respecting agreed boundaries.
3. Public interfaces and persisted schemas are shared contracts. Notify and get review from consumers before changing them.
4. Coordinate before editing the same files concurrently. Use small, focused branches/commits and resolve ownership conflicts explicitly.
5. Codex is a development tool, not a team member. It must not claim authorship for itself or assign work to a human without confirmation.
6. All changes receive a review appropriate to their risk; security and persistence changes need focused review.
7. Update documentation and decision records when behavior, contract, security posture, or support claims change.
8. A stub, sample, or demo must be labeled as such; it is not a completed integration.
9. Every stage/task has testable acceptance criteria and a status from BACKLOG, TODO, IN PROGRESS, REVIEW, DONE, BLOCKED.
10. Before a task, read `AGENTS.md`, the developer's profile/tasks, relevant module note, and dependencies. If the developer is unspecified, do not attribute the work; continue only when ownership is clear or use an explicitly unassigned coordination task.
11. After a task, inspect changes, run relevant checks, update task state/worklog/entry, and refresh affected shared documentation. Report checks and remaining gaps truthfully.

`DONE` means its acceptance criteria and required checks are met, not merely that code was written.
