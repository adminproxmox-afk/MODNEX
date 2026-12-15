# DAN-05 — Workspace and agent permissions threat model

- Date: 2026-12-15
- Task owner: Daniil, confirmed in chat.
- Status: DONE for the reviewed design; runtime security release gates remain unmet.
- Authorship: documentation prepared in the assistant session; no human authorship is claimed for these edits.

## Result

Added [the workspace and agent permissions threat model](../../../SECURITY_THREAT_MODEL.md). It describes the current no-execution boundary, protected assets and trust boundaries, a threat register with initial and residual risk, required controls, release gates, and open decisions. Linked it from the security, workspace, module and integration notes.

The model explicitly states that the current launcher has no agent provider, workspace file service, approval enforcement, tool executor, build runner or installer. It is a design/review artifact, not evidence that protections are implemented or an authorization to enable execution.

## Review and checks

- On 2026-12-15 Daniil confirmed joint approval with Vova in chat. The design review is complete; this is not a runtime security sign-off.
- `git diff --check`: passed (Git emitted only line-ending conversion warnings for edited Markdown files).
- No build or tests run: this task changes documentation only.

## Remaining work

- Implement and verify controls and denial-path tests before enabling any corresponding execution capability.
