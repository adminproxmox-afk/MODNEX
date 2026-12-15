# Security

- Owner: Daniil; Vova owns game-specific installation safety; threat model and release gate are joint.
- Current: no agent or file/process execution; no security enforcement exists.
- Draft: `IOperationApproval`, `IOperationJournal`, operation kinds in `SecurityAndLogging.cs`.
- Required: least-privilege scopes, explicit approval, untrusted tool request validation, audit record, safe path handling, secret redaction and install rollback.
- Acceptance: reviewed threat model and denial-path tests precede any real provider/tool integration. A policy interface alone is not security.
