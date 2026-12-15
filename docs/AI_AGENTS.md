# AI agent providers

Codex, Claude Code, and local model providers are **not integrated** in this build. Their cards/status in the product are informational only. Do not infer a CLI is installed or claim connection success.

## Provider boundary

The approved contract direction accepts `AgentRunRequest` with a workspace ID and immutable `ApprovedBriefSnapshot`. The AI Agent Manager verifies the snapshot/binding, creates the run ID and returns an `AgentRunSession` with typed events plus a terminal result. Provider tool calls/messages are untrusted; the manager validates and normalizes them before exposing a scoped `AgentToolRequest`. Provider protocols remain behind `IAgentProvider`. These are interfaces only; no provider process, availability check or authentication exists.

## Run lifecycle

Unavailable → Ready after an explicit diagnostic → Awaiting user review → Running → Succeeded / Failed / Cancelled. Every requested tool action is represented as a typed request with operation ID and digest, then checked by Security; provider code does not directly access files or launch commands. Run streams are one-shot in this foundation. Persistence/resume, authentication and secret storage are future tasks. Log provider identity/version, sanitized input summary, approved capability set, timestamps, output and errors.

## Integration questions

Choose supported versions and licensing, CLI/API strategy, authentication, rate/usage visibility, streaming protocol, update detection, and how revocation works. Do not invoke a shell command assembled from model output. Treat tool calls and generated paths as untrusted requests subject to the execution policy.
