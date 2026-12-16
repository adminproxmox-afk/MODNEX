# FND-01 contract revision

- Author: unconfirmed.
- Date: 2026-12-15
- Tasks: FND-01, VOV-01 and DAN-01.
- Goal: apply the confirmed MVP direction to the shared interfaces and their existing consumer.
- Changes: updated Core/Contracts and MinecraftAdapterSkeleton, the integration flow, contract and module notes, task boards, VOV-01 review and coordination log. Recorded concrete choices in [FND-01](../../../reviews/FND-01-reconciliation.md).
- Decisions: nullable workspace GUIDs for drafts, per-stage capability snapshots, four common pipeline fields, SHA-256 package identity, immutable reviewed context, explicit run lifecycle and expiring action approvals.
- Build: temporary .NET SDK 10.0.203. Final `dotnet build Modnex.slnx --nologo --no-restore -p:OutputPath=bin/ContractReview/` succeeded with 0 warnings and 0 errors. The running demo uses the usual Debug directory.
- Checks: an external .NET console harness passed 42 contract checks, including mismatched stages, draft execution, snapshot round trips and tampering, approval expiry and unsupported discovery without reads. An external Avalonia.Headless Release harness passed 29 checks at each of 1280×820 and 900×620. Its screenshot helper emitted CS0618. Both harnesses ran with `dotnet run --project Check.csproj` in their respective temporary directories.
- Remaining: joint DTO review. Storage, policy enforcement, Windows filesystem behavior, provider execution and actual game operations require separate implementation and tests. VOV-03 and VOV-06 retain the target and asset decisions.
