# WORK-01 — Workspace roots, path policy, and recovery

- Date: 2026-12-15
- Task owner: Daniil, confirmed in chat.
- Status: DONE for the jointly reviewed design; runtime enforcement and tests remain open.
- Authorship: proposal prepared in the assistant session; no human authorship is claimed for these edits.

## Result

Added [the workspace path/recovery proposal](../../../WORKSPACE_PATH_POLICY.md). It defines explicit user-selected roots, proposes local volumes only for MVP, rejects traversal/device/ADS/network path classes, denies reparse-point traversal, requires path validation and IO to share a handle-based boundary, and defines staged writes, quarantined deletes, explicit conflict-aware recovery, and a proposed retention/quota policy. Added an adversarial Windows test matrix with zero-side-effect denial expectations and documented picker/rebind behavior.

On 2026-12-15 Daniil confirmed joint approval with Vova in chat, including the 30-day/5 GiB recovery retention default. No Workspace Manager, path validation, file IO, journal, recovery store or tests were implemented; these remain follow-on implementation work.

## Checks

- `git diff --check`: passed (Git emitted only line-ending conversion warnings for edited Markdown files).
- No build or tests run: documentation-only proposal.

## Remaining work

- Implement handle-bound IO and real Windows denial/race/recovery tests only after the policy is approved.
