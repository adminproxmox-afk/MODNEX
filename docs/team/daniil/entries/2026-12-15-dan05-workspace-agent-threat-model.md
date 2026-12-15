# DAN-05 — Workspace and agent permissions threat model

- Date: 2026-12-15
- Task owner: Daniil, confirmed in chat.
- Status: REVIEW; joint review is pending.
- Authorship: documentation prepared in the assistant session; no human authorship is claimed for these edits.

## Result

Added [the workspace and agent permissions threat model](../../../SECURITY_THREAT_MODEL.md). It describes the current no-execution boundary, protected assets and trust boundaries, a threat register with initial and residual risk, required controls, release gates, and open decisions. Linked it from the security, workspace, module and integration notes.

The model explicitly states that the current launcher has no agent provider, workspace file service, approval enforcement, tool executor, build runner or installer. It is a design/review artifact, not evidence that protections are implemented or an authorization to enable execution.

## Review and checks

- DAN-05 moved to REVIEW, pending Vova's review of game/install and UI boundary impacts and Daniil's security review.
- `git diff --check`: passed (Git emitted only line-ending conversion warnings for edited Markdown files).
- No build or tests run: this task changes documentation only.

## Remaining work

- Joint reviewers resolve the documented policy questions, especially Windows reparse-point handling, process isolation and provider network access.
- Implement and verify controls and denial-path tests before enabling any corresponding execution capability.
