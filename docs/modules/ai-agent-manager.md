# AI Agent Manager

- Owner: Daniil.
- Current: no process, SDK, authentication, availability probe or provider run. UI says providers are unavailable.
- Draft: `IAgentProvider`, `IAgentManager`, `ProviderDescriptor`, `AgentRunRequest`, `AgentEvent`.
- Responsibilities: resolve provider by key, report verified status, own run/session state and sanitize persisted events. Provider adapters own protocol translation only.
- Open: CLI/API transport, schema for tool requests, persistence location, auth and cancellation semantics.
- Acceptance before enablement: integration tests with fake provider, failure/cancellation behavior, credential redaction and security review.
