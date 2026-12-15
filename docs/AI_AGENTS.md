# AI agent providers

Codex, Claude Code, and local model providers are **not integrated** in this build. Their cards/status in the product are informational only. Do not infer a CLI is installed or claim connection success.

## Provider boundary

The approved contract direction accepts `AgentRunRequest` with a workspace ID and immutable `ApprovedBriefSnapshot`. The AI Agent Manager verifies the snapshot/binding, creates the run ID and returns an `AgentRunSession` with typed events plus a terminal result. Provider tool calls/messages are untrusted; the manager validates and normalizes them before exposing a scoped `AgentToolRequest`. Provider protocols remain behind `IAgentProvider`. These are interfaces only; no provider process, availability check or authentication exists.

## Run lifecycle

The manager validates the approved snapshot and workspace binding, allocates the run ID, then returns an `AgentRunSession`. State transitions are `Queued → Running`, with `AwaitingApproval` allowed while a tool request waits for a user decision; terminal states are `Succeeded`, `Failed` and `Cancelled`. A terminal state is immutable. `CancelAsync` is idempotent and requests cooperative cancellation; it does not claim the run stopped until the provider has stopped. If stop cannot be confirmed, the run fails with `CancellationUnconfirmed`. A cancellation token passed to `StartAsync` cancels admission only. Cancelling event enumeration detaches that consumer and does not implicitly stop the run.

Events are manager-normalized, single-consumer and one-shot. Each event has a per-run sequence starting at 1; sequence strictly increases. Exactly one terminal event (`Completed`, `Failed` or `Cancelled`) precedes stream completion. `AgentRunSession.Completion` is authoritative and completes after the stream; terminal state and failure code must agree between the result and final event. Consumers must not infer success from an event message.

Expected failures use `AgentFailureCode` (`ProviderUnavailable`, `AuthenticationRequired`, `RateLimited`, `Timeout`, `TransportFailure`, `InvalidResponse`, `ContentRejected`, `CancellationUnconfirmed`, `Internal`) and a host-authored safe message. Retryability is explicit. Provider adapters map expected protocol errors to these codes; unhandled exceptions are caught at the manager boundary and mapped to a generic `Internal` failure. Raw exception messages, credentials, request/response payloads, and provider tool arguments are not copied into UI events or diagnostics. Redaction must happen before display or persistence; allowlisted structured fields are safer than regex-only secret filtering.

MVP decision, approved in joint review: no stream replay or resume after app restart. The session stream is in-memory and one-shot. A production provider is gated on durable, redacted run/event persistence, a documented retention schedule/quota, and recoverable terminal state; these are not implemented by this contract change. Do not silently claim a disconnected consumer stopped the provider. Every requested tool action remains a typed request with operation ID and digest, checked by Security; provider code never accesses files or launches commands directly.

## Integration questions

Choose supported versions and licensing, CLI/API strategy, authentication, rate/usage visibility, streaming protocol, update detection, and how revocation works. Do not invoke a shell command assembled from model output. Treat tool calls and generated paths as untrusted requests subject to the execution policy.
