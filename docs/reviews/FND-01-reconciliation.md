# FND-01 contract reconciliation

2026-12-15 · REVIEW · Human author unconfirmed

The supplied reconciliation reports acceptance of the MVP direction. The implementation below records the concrete C# choices for both owners to review. Inputs include the supplied DAN-01 review and [VOV-01](VOV-01-contract-review.md). See [integration](../INTEGRATION.md) for the data flow and service obligations.

| Boundary | Representation in this revision |
|---|---|
| Project and workspace | Optional `Guid? WorkspaceId` in project, creation and preview context. Required nonempty workspace ID for execution. The display path stays on the local binding. Workspace Manager owns the read/write boundary. |
| Game selection | `GameTarget` with stable keys, exact version strings and `LoaderSelection`. Unspecified blocks execution, NotApplicable requires adapter confirmation, Selected requires a real key. |
| Evidence | Build, Test and Install have independent reports. States are Unknown, Planned, Partial, Verified and Unsupported. Compare the exact target, operation, adapter version and schema v1. |
| Discovery | A scoped `IReadOnlyGameFolder` exposes metadata reads for one selection. Unsupported discovery returns a typed result. |
| Stage records | `PipelineOperation` carries scope, capability evidence and timestamps. Common result fields are operation ID, status, diagnostics and artifacts. Test and installation details use separate result records. |
| Artifact identity | Stable ID, kind, relative display path and SHA-256. Test and install consume the package reference. Install also carries the approved plan hash and destination ID. |
| Review and execution | Agent Manager receives an approved revision reference. The provider receives the resolved immutable brief and context. Explicit action approvals bind the operation scope, kind, target, ordered arguments and expiry. |
| Lifecycle | Manager allocates run IDs, exposes typed events, cancellation and terminal results. Persistence and recovery are service obligations. No restart resume in the MVP. |

## Remaining work

- **FND-01, Daniil and Vova** — review the specific DTOs and method signatures above together before closing the contract tasks.
- **DAN-03 / DAN-04** — reconcile the earlier SQL draft with nullable workspace IDs, target and snapshot storage, operation identity, recovery records and project transitions before migrations.
- **DAN-05 / WORK-01** — review scoped handle lifetime, Windows link policy, approval storage, replay handling and recovery before any file, process or network execution.
- **DAN-06** — specify provider transport, event delivery and failure handling before connecting a provider.
- **VOV-03 / VOV-04** — select the Minecraft target and validate the build, test and rollback workflow against fixtures. **VOV-06** covers asset provenance.

The launcher uses demo content. The only game adapter is an unsupported skeleton. This change defines contracts and value validation. Storage, approval enforcement, providers and real game operations remain future work.
