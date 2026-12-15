# DAN-05 — Workspace and agent permissions threat model

- Status: design reviewed and accepted by Daniil, who confirmed Vova's joint approval in chat; **runtime security gates remain unmet**
- Date: 2026-12-15
- Owner: Daniil (task owner confirmed); workspace/game UX and installation boundary require Vova review
- Scope: local Windows desktop launcher, user-selected project workspace, AI provider data flow, future tool execution, and separate game-installation discovery/install paths

## Executive summary

The current app has no agent provider, workspace filesystem service, operation approval enforcement, tool executor, build runner, or installer. Project metadata persists locally, but creating a project does not create or access a workspace. The immediate security posture is safe only while those execution capabilities remain unavailable.

The highest-risk future paths are:

1. Indirect prompt injection or malicious provider output persuades a tool with the user's authority to disclose or alter files.
2. Path traversal, a Windows reparse point, or a race redirects an apparently in-workspace operation to another location.
3. A stale, replayed, forged, or overbroad approval authorizes a different operation than the user reviewed.
4. An unsandboxed build/tool process runs code with the launcher's full user privileges, reads credentials, changes unrelated files, or accesses the network.
5. A destructive install partially fails and damages a game installation without a verified recovery path.

Treat every provider response, skill, project file, build script, downloaded artifact, path, and tool argument as untrusted data. UI confirmation and prompt instructions are not security boundaries. Do not enable agent writes, process execution, or installation until the release gates in this document pass.

## Current system and trust boundaries

```mermaid
flowchart LR
    U[User] --> UI[Avalonia UI]
    UI --> PM[Project Manager]
    PM --> DB[(Local SQLite metadata)]
    UI -. future approved run .-> AM[Agent Manager]
    AM -. untrusted request/response .-> P[External provider]
    AM -. scoped request .-> SEC[Security policy and approval]
    SEC -. mediated IO .-> WS[Workspace Manager]
    WS -. local files .-> FS[User-selected workspace]
    GA[Game adapter] -. read-only selected scope .-> GI[Game installation]
    PIPE[Build/test/install pipeline] -. future, separately gated .-> GI
```

Current code implements project metadata, settings, startup composition, and an illustrative UI. It does not implement the dotted provider/workspace/pipeline flows. The approved contracts place the intended boundaries in `IAgentManager`, `IOperationApproval`, `IOperationExecutor`, `IOperationJournal`, `IWorkspaceManager`, and `IReadOnlyDirectoryScope`; those interfaces do not enforce the requirements below by themselves.

| Boundary | Data/control crossing it | Required security interpretation |
|---|---|---|
| User/UI → application services | Names, targets, workspace choice, approval decision | User input is validated. UI state is not authorization; application services repeat all checks. |
| Application → SQLite/settings | Project metadata, IDs, local paths, configuration | Local data is sensitive to the current OS account; database contents are not cryptographically protected by this design. |
| Launcher ↔ provider | Approved brief/context, provider events, tool-call JSON | Provider is an external untrusted party. Send only reviewed/minimized data; treat every response as attacker-controlled. |
| Launcher → workspace filesystem | Relative paths and file operations | The workspace ID is a lookup key, not permission. The manager resolves and performs each operation in one controlled boundary. |
| Launcher → child process | Executable, arguments, environment, working directory, inherited handles | A normal child process runs with the user's authority unless a separately verified isolation boundary restricts it. |
| Adapter → game installation | Selected installation metadata and files | Discovery is read-only and scoped to the exact user-selected root. It grants no install permission. |
| Installer → game installation | Package, destination, change plan, rollback data | Separate high-impact operation requiring fresh explicit approval, verified package identity, backup, and tested recovery. |

## Assets and attacker goals

| Asset | Security property / consequence of loss |
|---|---|
| User workspace source, notes, credentials accidentally placed there, generated files | Confidentiality and integrity; unauthorized reads leak private data and unauthorized writes/deletes can destroy work. |
| Game installation and user saves/configuration | Integrity and availability; unsafe install or rollback can corrupt a game profile or unrelated files. |
| Provider credentials and local settings | Confidentiality/account integrity; token theft permits provider account misuse and unexpected charges. Credentials must not be stored in ordinary settings or project rows. |
| Approved brief/context, target, skills and capability evidence | Integrity; stale context can cause the user to approve one plan while the agent acts on another. |
| Approval grant and operation journal | Authorization and accountability; reuse or mutation can authorize unreviewed actions or hide outcomes. |
| SQLite database and migration backups | Confidentiality/integrity/availability; stores project metadata and may later contain paths, run history, and audit records. Same-user malware can modify them. |
| Launcher process, child processes, OS account and other user files | Integrity/confidentiality boundary; code execution under the normal user can reach more than the selected workspace. |
| Provider request/response data and user consent | Confidentiality and informed consent; unreviewed context can disclose local paths, source, or personal information. |

Assumed adversaries include malicious or compromised providers; indirect prompt injection embedded in repository files, documentation, assets, issue text, build output, or skills; malicious/corrupt project content; an untrusted downloaded artifact; a local process racing filesystem changes; and accidental user approval caused by misleading summaries. This model does not treat an administrator or malware already running as the same user as contained by an in-process permission check.

## Threat register

Ratings describe risk **if the future capability is enabled without the listed mitigation**. Residual ratings assume the mitigation is implemented and tested. `Critical` or `High` residual risk blocks release of the affected capability.

| ID | Threat / impact | Initial risk | Required mitigation before capability ships | Residual risk / owner |
|---|---|---:|---|---|
| T01 | Direct or indirect prompt injection causes an agent to request secret reads, destructive writes, process launch, or data exfiltration. | Critical | No provider text executes directly. Validate structured tool calls against a versioned allowlist and strict schemas. Tool policy is host-owned and default-deny. Separate untrusted content from policy in data structures; do not rely on model refusal or prompt wording. Show the exact operation and affected files before approval. | High: prompt injection cannot be reliably removed from model behavior; constrain impact with policy, per-operation approval, data minimization and process isolation. Daniil + Vova. |
| T02 | Traversal, absolute/device/UNC paths, alternate data streams, case/normalization aliases, or malformed path syntax escapes the selected workspace. | Critical | Accept relative paths only. Reject rooted paths, `.`/`..`, empty/invalid segments, device namespace paths, UNC/network roots unless separately approved, and alternate data stream syntax. Normalize once using Windows semantics, then verify the resolved target is beneath the canonical root. The actual IO must occur in Workspace Manager; a separate “allowed” check is not authorization. | Medium: platform/API edge cases remain; exhaustive Windows path tests are required. Daniil. |
| T03 | Symlink, junction, mount point, or other reparse point redirects IO outside the workspace, including a TOCTOU swap after validation. | Critical | Define a documented reparse-point policy. MVP recommendation: deny traversing reparse points for writes/deletes and deny escapes for reads; inspect each path component. Use handle-based/reparse-aware operations and bind validation to the opened object where possible. Revalidate during the operation and test races. Lexical canonicalization alone is insufficient. | High until Windows implementation and race tests prove the boundary. Daniil; Vova for selected game roots. |
| T04 | Forged, stale, replayed, or overbroad workspace/approval identity authorizes another project, workspace, target, operation, or destination. | Critical | Resolve every ID server-side and check current binding. Recompute a versioned canonical request digest over kind, tool, project/workspace/run IDs, target, exact canonical arguments/content hash, destination, and relevant artifact/brief hashes. Bind grant to operation ID and digest; check expiry and atomically consume once. Rebinding, target/context change, artifact replacement, or changed arguments invalidates approval. UUIDs alone grant no authority. | Medium: local same-user tampering with the app/database is not cryptographically prevented. Daniil. |
| T05 | Approval UI misrepresents provider intent, hides paths/effects, or users approve an unbounded/folder-wide request. | High | Generate summaries from validated host-side arguments, not provider-supplied descriptions. Display operation kind, exact relative paths, proposed changes, data sent externally, destination, expiry, and recovery. No blanket session approval for process/network/install in the initial release. Denial/cancel must produce no side effects. | Medium: social engineering remains possible; user review is not a substitute for enforcement. Daniil + Vova. |
| T06 | Child process/build script runs with full user privileges, reads files outside workspace, steals secrets, launches persistence, or reaches the network. | Critical | Do not execute model-generated shell text. Default-deny process and network operations. If build/process support is approved, use an explicit executable allowlist, structured args, sanitized environment, bounded working directory, no inherited secrets/handles, timeout/resource limits, cancellation/kill, captured output, and a tested Windows isolation boundary. Evaluate AppContainer/Windows Sandbox as separate design choices; do not describe ordinary process launch as a sandbox. | High: even OS isolation does not eliminate kernel/runtime escapes or user-approved destructive actions; document supported Windows editions and residual host risk. Daniil + Vova. |
| T07 | Provider or child process exfiltrates source, absolute paths, secrets, or private history over an otherwise valid connection. | Critical | Minimize provider context; omit absolute paths and credentials. Preview/export the exact context and disclose provider destination/retention. Keep provider credentials in OS-protected storage. Treat outbound network as separately controlled, default-deny for tools, and never let a tool silently forward file contents. Redact events/logs before display/persistence. | High: data intentionally sent to a provider is subject to that provider's systems and policies; user consent and provider selection remain material. Daniil. |
| T08 | Malicious skill, package, archive, or artifact injects code or writes outside the workspace during extraction/build/install. | High | Pin skill source/version/hash/trust state; review and disable untrusted skills by default. Verify artifact hashes before test/install. Extract archives with traversal, link, size, count and expansion-ratio limits. No automatic download/execute. Separate read-only discovery, build, test, and install permissions. | Medium: supply-chain compromise of a trusted source remains. Daniil + Vova. |
| T09 | Cancellation, crash, disk-full, or partial write leaves files modified while the journal falsely says denied/cancelled/succeeded. | High | Record intent before first mutation; stage writes and atomically replace where possible; record hashes/diffs and actual terminal outcome. Make cancellation cooperative and report if a process could not be stopped. Test rollback-failure reporting; never claim success or restored state without verification. | Medium/High for arbitrary external build/install behavior; preserve explicit recovery instructions. Daniil + Vova. |
| T10 | Malicious content or tool loops exhaust disk, memory, CPU, database, provider budget, or UI responsiveness. | High | Bound file count/bytes/depth, output/event size, prompt/context size, process wall time/CPU/memory, provider calls and retry count. Apply quotas before writes; stream with limits; cancel and clean temporary files. Surface incomplete/denied outcomes. | Low/Medium subject to adversarial load testing and provider-side limits. Daniil. |
| T11 | Local database, backup, or journal is read/modified by another process running as the same user; logs leak content or paths. | High | Keep files in the user's local app-data profile with restrictive inherited ACLs; store no secrets; minimize/retention-limit event content; redact before logging. Validate database integrity and backup before migration/restore. Do not claim encryption or tamper-proof audit. | High against same-user malware; outside the protection offered by a normal desktop process. Daniil. |
| T12 | UI or status reports imply a connection, approval, build, test, or install succeeded when no observable proof exists. | Medium | Tie “allowed”, “connected”, “built”, “tested”, “installed”, and “restored” states to typed, current evidence and operation IDs. Keep demo/unsupported/unverified states explicit; surface partial recovery and stale capability data. | Low after UI and adapter contract review. Daniil + Vova. |

## Required policy defaults

These are proposed defaults for implementation review, not controls already present in code:

1. **No workspace means no execution.** Drafts may be saved without a workspace. Every execution request re-resolves an available binding; missing/stale bindings deny the request.
2. **Deny by default.** Unknown tool keys, operation kinds, JSON fields, scope IDs, provider keys, artifact hashes, and approval states are rejected. User-facing failure is safe and explicit.
3. **Separate operation scopes.** Read, write, delete, process, network, build, test, discovery, and install are distinct permissions. Permission to read does not imply write; a project workspace does not imply access to a game installation.
4. **Approval is exact and short-lived.** No persistent folder-wide grant. A grant is one-time, bound to exact canonical request and expires. Any change to request/context/target/destination invalidates it.
5. **First provider milestone.** Keep process launch, arbitrary network tools, install, and access outside selected workspace disabled. Read/write support, if enabled, must have bounded operations and explicit user approval for mutation; all controls remain in the host.
6. **Secrets and provider data.** Secrets are not part of briefs, project records, skills, logs, or tool arguments. User chooses provider and can inspect what source/context will leave the device. Provider output is always untrusted.
7. **Recovery and audit.** Journal operation intent/outcome separately from agent prose. A failed rollback is a distinct, visible terminal condition. Audit is local troubleshooting evidence, not tamper-proof non-repudiation against the same user account.

## Release gates and security tests

| Gate | Required before | Minimum evidence |
|---|---|---|
| G0 — Current foundation | Any capability claims beyond project metadata/demo | No provider, workspace IO, process launch, or installation is present; demo labels remain accurate. |
| G1 — Workspace reads/writes | Workspace binding or project file operations are enabled | Reviewed Windows path/reparse-point policy; tests for traversal, rooted/UNC/device/ADS paths, mixed separators, junction/symlink at every component, path swap race, ACL denial, stale binding, wrong project/workspace/run, byte/file/depth quotas, cancellation, and disk-full. Denial tests prove zero side effects. |
| G2 — Provider tools | A provider can request tools | Prompt injection from source/docs/build output; malformed/oversized JSON; unknown tool; forged scope IDs; changed digest; expired/replayed grant; approval denial/cancel; provider output containing secrets/paths; outbound-data preview and redaction tests. No shell/process/network by default. |
| G3 — Process/build | Build scripts or tools execute | Threat-model update for the actual isolation mechanism; executable/argument/environment validation; no inherited credential handles; timeout/resource exhaustion; cancellation/kill; workspace escape attempt; OS-version matrix and documented residual risk. |
| G4 — Game installation | Any game file can be changed | Separate exact destination and artifact hash approval; verified backup before writes; failure/cancel/rollback tests including failed rollback; proof that discovery remains read-only and selected-profile scoped. Vova's adapter review required. |

The test cases in VOV-01 and DAN-01 remain acceptance requirements. Add actual Windows integration tests against disposable temporary directories and reparse points; mocks alone do not validate filesystem race behavior.

## Accepted residual risks and capability gates

- Prompt injection is an inherent model/data-flow risk. The design can bound authority and data exposure but cannot guarantee the model will obey instructions.
- Running a process with the normal user token exposes all data and services that user can access. A child process and a restricted working directory are not a sandbox.
- A malicious process already running as the same user can modify local database, backup, skills, workspace and journal. This product does not promise tamper-proof local audit.
- OS vulnerabilities, malicious kernel drivers, privileged malware, physical access, and provider-side data retention/breach are outside the launcher's ability to fully mitigate.
The approved MVP decisions are:

- Reject UNC and mapped network workspace roots; accept explicitly selected local fixed/removable volumes only.
- Refuse reparse-point traversal and fail closed unless implementation proves a handle-bound path walk for the supported Windows/filesystem matrix. Canonical string checks alone are insufficient.
- Workspace Manager owns and mediates file IO; a Tool Executor may call it but cannot bypass its checks.
- Keep process/build execution disabled until a separate isolation design and G3 evidence are accepted. Permit only the configured provider transport; deny arbitrary network tools by default.
- Store provider credentials only in OS-protected storage. No credentials or provider authentication are implemented yet.
- Treat run/event retention and archive extraction limits as implementation gates. Do not enable durable production provider runs until a retention schedule/quota is documented; do not enable archive extraction until count/size/depth limits and traversal defenses are tested.

The [WORK-01 workspace path/recovery policy](WORKSPACE_PATH_POLICY.md) records the approved local-root, reparse-point, identity-binding, staging, quarantine, recovery, and retention defaults. Daniil confirmed joint approval with Vova in chat. This approves the design direction; it does not pass runtime security release gates G0-G4 or claim the controls are implemented.

## References

- OWASP describes prompt injection as untrusted input influencing model behavior and distinguishes the resulting excessive-agency impact: [LLM01:2026 Prompt Injection](https://genai.owasp.org/llm2026/llm012026-prompt-injection/), [LLM06:2025 Excessive Agency](https://genai.owasp.org/llmrisk/llm062025-excessive-agency/?lang=us).
- Microsoft documents that Windows reparse-point handling affects file operations and that reparse-point-aware opening behavior must be considered: [Reparse Point Operations](https://learn.microsoft.com/windows/win32/fileio/reparse-point-operations), [Reparse Points and File Operations](https://learn.microsoft.com/en-us/windows/win32/fileio/reparse-points-and-file-operations).
- Microsoft describes AppContainer and Windows Sandbox as isolation options; this model does not assume the launcher currently uses either: [Application isolation](https://learn.microsoft.com/en-us/windows/security/book/application-security-application-isolation), [Win32 app isolation overview](https://learn.microsoft.com/windows/win32/secauthz/app-isolation-overview).
- Internal basis: [VOV-01 review](reviews/VOV-01-contract-review.md), [DAN-01 review](reviews/DAN-01-contract-review.md), [FND-01 reconciliation](reviews/FND-01-reconciliation.md), and `Core/Contracts/Workspace.cs`, `Agents.cs`, and `SecurityAndLogging.cs`.
