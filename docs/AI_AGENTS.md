# AI agent providers

Codex, Claude Code, and local model providers are **not integrated** in this build. Their cards/status in the product are informational only. Do not infer a CLI is installed or claim connection success.

## Provider boundary

An eventual provider reports capabilities and availability, starts a run from a structured request, streams typed events, supports cancellation, and returns outcome/artifact references. A provider must not receive unrestricted host access by default. The application owns policy, workspace scope, approvals, logs, and state transitions; provider-specific transport stays in an infrastructure adapter.

## Run lifecycle

Unavailable → Ready after an explicit diagnostic → Awaiting user review → Running → Succeeded / Failed / Cancelled. Log provider identity/version, sanitized input summary, approved capability set, timestamps, output and errors. Secrets come from an OS credential store or user-supplied secure channel, never source control or ordinary preferences.

## Integration questions

Choose supported versions and licensing, CLI/API strategy, authentication, rate/usage visibility, streaming protocol, update detection, and how revocation works. Do not invoke a shell command assembled from model output. Treat tool calls and generated paths as untrusted requests subject to the execution policy.
