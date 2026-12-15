# WORK-01 — Workspace roots, path policy, and recovery

- Status: **design reviewed and accepted by Daniil, who confirmed Vova's joint approval in chat; implementation remains outstanding**
- Date: 2026-12-15
- Owner: Daniil (confirmed in chat); design approval is joint, while Windows implementation and verification remain outstanding
- Scope: user-selected project workspaces on Windows, mediated file operations, and recovery of launcher-authored workspace changes

## Current boundary

The application does not currently bind workspace roots or perform workspace file IO. Projects can be saved as drafts without a workspace. `WorkspaceId` is a local lookup key, never an access grant. This proposal does not enable execution; file operations remain unavailable until the security review and implementation gates below pass.

## Approved root policy

1. **User selects each root.** Open a native folder picker and show the selected folder before binding it. No scan of drives, home folders, game folders, or network shares. Creating a new project subfolder is a separate, explicit UI action with its resulting path shown before creation.
2. **Require an existing directory.** Reject files, missing roots, inaccessible roots, device/NT namespace paths, UNC paths, and mapped network drives. For the MVP, accept local fixed or removable volumes only. Do not create the selected root implicitly. Network support requires a separate policy for identity, offline state, and recovery.
3. **Keep the binding local and bind to directory identity.** Store the canonical root and a root identity (volume identity plus directory file ID) in the local workspace store; expose only an opaque `WorkspaceId` and display-only path to other services. Recheck identity and availability on every operation. If the path is replaced or resolves to a different directory, mark the binding stale and require the user to select/rebind explicitly; never silently adopt the replacement. Do not send absolute roots to providers or include them in exported prompts/logs. A status probe grants no IO authority.
4. **Rebinding is explicit.** “Change folder” creates/revalidates a binding and invalidates cached context, approvals, and runs for the old binding. Do not move, merge, or delete files during rebind/unbind. Existing drafts may omit `WorkspaceId`; execution requires a current available binding for the same project.
5. **Use least privilege per operation.** Accept only relative paths and typed read/enumerate/write/delete requests. Reject rooted paths, `.`/`..`, empty or invalid segments, device syntax, drive prefixes, alternate data streams, and paths outside the selected root after Windows-aware resolution. Bound file count, depth, input/output bytes, and temporary storage; proposed numeric limits need product review before implementation.

## Reparse points and race resistance

For the MVP, refuse a selected root whose resolution depends on a reparse point and refuse to traverse any reparse point in an operation path, including symlinks, junctions, and mount points. This may make some linked developer workspaces unavailable; do not silently follow a link or broaden scope. Return a clear `Unsupported`/denied diagnostic that identifies only the relative component. Deny mutation of files with multiple hard links unless the implementation uses staged replacement that proves it changes only the selected directory entry. Reserve `.modara` (and equivalent internal names) for launcher-managed recovery; provider tools cannot read, enumerate, or modify it.

Path string normalization and `GetFullPath` containment checks are defense in depth, not the authorization boundary. Validation and the actual open/replace/delete must share the same handle-based operation boundary. The implementation must inspect reparse points without following them and bind later work to the opened objects; if it cannot demonstrate this for the supported Windows/filesystem matrix, it must deny mutation. Microsoft documents the need for reparse-aware handling and `FILE_FLAG_OPEN_REPARSE_POINT`; that flag opens the reparse point itself and is not, by itself, proof that a multi-component path walk is race-safe ([Reparse Points and File Operations](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-points-and-file-operations), [CreateFileW](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-createfilew)).

## Change and recovery policy

- **Journal before effects.** Persist an operation ID, project/workspace/run scope, exact relative target, request digest, intended action, and `Prepared` state before modifying user files. Persist no raw provider payload or absolute path in provider-visible data.
- **Write via staging.** Create a unique temporary sibling on the same volume, enforce quotas, write and flush the complete content, calculate its digest, then atomically replace the target where the filesystem supports it. Preserve the prior file as a recovery object before replacement. Verify the final digest and record the actual outcome.
- **Delete via quarantine.** Do not permanently delete in the first release. Rename the target into an operation-specific recovery area on the same volume; record its original relative path and hash. If a safe same-volume move cannot be guaranteed, deny the delete.
- **No recursive cleanup.** Unbinding a workspace, removing a project, or uninstalling the launcher never removes user workspace files or recovery data. Temporary cleanup may remove only files carrying a completed operation's known operation ID, after verifying they remain under the managed recovery root.
- **Recovery is explicit and conflict-aware.** Offer “Restore” for a failed or user-reverted operation. Before restoring, verify the recovery object digest and compare the current target with the post-operation digest. If the current target changed independently, do not overwrite it; report a conflict for user choice. Never report `Restored` until the restored bytes are re-read and verified.
- **Record truthful partial outcomes.** Distinguish `Succeeded`, `Failed`, `Cancelled`, `Denied`, `RecoveryAvailable`, `Restored`, `RecoveryNeeded`, and `RecoveryExpired` (exact wire enums remain for review). A cancellation request does not mean rollback succeeded. If rollback fails, retain the original and staged/recovery objects and show the affected relative paths and manual recovery steps.
- **Retention.** Keep recovery material for 30 days with a 5 GiB per-workspace quota. Do not silently purge data to satisfy the cap: block further mutations and ask the user to review/export/clear recoveries. Export and cleanup UI remain implementation work.

Recovery objects should be private to the selected workspace or a securely managed same-volume directory, protected by current OS ACLs, and excluded from prompts, builds, and provider context. Store a manifest keyed by `OperationId` with original/current hashes and relative paths. The operation journal remains the source of operation outcome; recovery outcome is separate. A backup is not an authorization grant.

## Required denial and recovery verification

Before enabling workspace IO, Windows integration tests on disposable directories must verify the policy and assert zero side effects on denial:

| Case | Expected result |
|---|---|
| Cancel picker, select a file, or select a missing/inaccessible root | No binding or filesystem mutation |
| UNC, mapped network, device namespace, rooted/drive-qualified path, ADS, invalid segment, `.`/`..`, mixed-separator traversal | Deny before IO |
| Case/Unicode aliases, trailing dot/space, reserved device names, selecting a volume root, and root-prefix sibling (`C:\work` vs `C:\work-old`) | Deny ambiguous/invalid segments and volume roots; never accept a sibling as contained |
| Root or each intermediate/final component is a symlink, junction, mount point, or other reparse point | Deny without following it |
| Selected path is replaced with another directory at the same spelling, or existing file has multiple hard links | Mark binding stale / deny unsafe mutation |
| Request targets reserved `.modara` recovery/internal data | Deny without exposing internal files |
| Swap a checked path component to a reparse point between validation and open | Deny or operate only on the already validated handle; no outside-root read/write |
| Root removed, volume disconnected, ACL revoked, wrong project/workspace/run ID, stale binding or changed digest | Deny with no side effects |
| Write interruption, cancellation, disk full, locked target, process crash, corrupt recovery manifest, failed rollback | Preserve recoverable originals; report actual state and never claim success/restored without verification |
| Recovery target independently changed after the original operation | Conflict; do not overwrite current bytes |
| Quota exceeded or cleanup sees an unknown operation ID | Refuse mutation; leave unknown data untouched |

Use real Windows filesystem integration tests for reparse-point and race cases; mocks and lexical path tests do not establish the IO boundary. Test the supported filesystem/Windows matrix, including removable media if accepted.

## Approval record and implementation release gate

- Approval: Daniil confirmed that he and Vova accept the policy direction in chat on 2026-12-15.
- Security/UX decisions accepted: local roots only; deny reparse traversal; use handle-bound IO or deny; keep workspace IO inside Workspace Manager; retain recovery for 30 days/5 GiB and never silently purge it; keep workspace and game-installation scopes separate.
- Numeric per-operation file, depth, byte and temporary-storage limits must be set before IO is enabled; the implementation release gate requires those values and adversarial tests.
- WORK-01 design task is complete. No workspace filesystem service, Windows path enforcement, journal, backup, recovery UI, or tests are implemented by this document. These remain runtime release gates and follow-on implementation work.

This policy builds on the [DAN-05 threat model](SECURITY_THREAT_MODEL.md), [VOV-01 workspace review](reviews/VOV-01-contract-review.md), [workspace contract](../src/Modnex.Launcher/Core/Contracts/Workspace.cs), and the current [workspace overview](WORKSPACE.md).
