# Security

- Owner: Daniil; Vova owns game-specific installation safety; threat model and release gate are joint.
- Current: no agent or file/process execution; no security enforcement exists.
- Approved contract direction: `AgentToolRequest` has stable operation/run/project/workspace identifiers and canonical argument digest. `ApprovalGrant` is bound to the operation ID, digest and expiry; `IOperationExecutor` must validate it before execution. Approval also supports manually initiated operations without a run. `IOperationJournal` records typed actor/outcome and digest.
- Required: least-privilege scopes, explicit approval, untrusted tool request validation, audit record, safe path handling, secret redaction and install rollback.
- Current status: contracts only; no digest calculation, grant issuance/verification, tool allowlist, file IO or audit persistence is implemented. [DAN-05 threat model](../SECURITY_THREAT_MODEL.md) and [WORK-01 path policy](../WORKSPACE_PATH_POLICY.md) have design approval; runtime security gates remain unmet.
- Acceptance: reviewed threat model and denial-path tests precede any real provider/tool integration. A policy interface alone is not security.
