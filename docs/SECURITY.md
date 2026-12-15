# Security model

No agent process or game-file operation runs in the current build. Future execution is high risk because providers may emit arbitrary code, commands, paths, or assets.

## Required controls before enabling execution

- User-selected workspace and per-run least-privilege access.
- Operation-bound approval for sensitive commands, network access, writes/deletion and installation. Approval is tied to operation ID, canonical request digest and expiry.
- Never execute model text directly through a shell; validate structured tool requests against an allowlist and policy.
- Use process isolation where available; document residual host risks and do not call it a sandbox unless it is one.
- Canonicalize paths and defend against traversal, symlinks/reparse points and time-of-check/time-of-use races.
- Keep credentials in OS-protected storage; redact secrets from logs.
- Record consent, provider/version, actions, file diffs, failures and rollback data.
- Verify downloads and skill provenance; avoid silent updates.

The [DAN-05 workspace and agent threat model](SECURITY_THREAT_MODEL.md) is prepared for joint review; it is not a security sign-off. It records required mitigations, residual risks and release gates. The current contracts define untrusted `ProviderToolCall` input, manager-normalized `AgentToolRequest`, `ApprovalGrant`, `IOperationApproval`, `IOperationExecutor`, `IOperationJournal` and mediated workspace file operations. They do **not** calculate canonical digests, validate grants, enforce a tool allowlist, or implement IO. Installation must be opt-in and reversible where possible. Security review is a release gate, not a checkbox implied by a provider integration.
