# AI Agent Manager

- Owner: Daniil.
- Current: no process, SDK, authentication, availability probe or provider run. UI says providers are unavailable.
- Approved contract direction: `AgentRunRequest` pins an `ApprovedBriefSnapshot` and workspace ID; manager creates the run ID and returns one-shot normalized events plus a terminal result. Raw `ProviderToolCall` data is untrusted; manager assigns scope/operation IDs, validates and hashes it into `AgentToolRequest` before approval/execution.
- Types: `IAgentProvider`, `IAgentManager`, `AgentRunSession`, `AgentProviderEvent`, `AgentEvent`, `AgentToolRequest`.
- Responsibilities: resolve provider, verify snapshot and workspace binding, own run state/cancellation, sanitize messages and validate tool calls. Provider adapters own protocol translation only.
- DAN-06 contract decision (jointly approved): manager-created run ID; single-consumer one-shot events with manager-assigned monotonic sequence and exactly one terminal event; `Completion` authoritative after stream end. `CancelAsync` is idempotent/cooperative; inability to confirm stop is a typed failure. Expected errors map to `AgentFailureCode` and safe host-authored messages. Session/event replay is deferred, and durable redacted run/event storage with retention limits is required before production provider execution.
- Deferred: provider CLI/API transport, persistent event storage/resume, auth, concrete tool schemas and availability probes.
- Acceptance before enablement: integration tests with fake provider, failure/cancellation behavior, credential redaction and security review.
