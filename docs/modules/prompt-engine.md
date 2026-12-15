# Prompt Engine

- Owner: Daniil.
- Current: `GenerateBrief` in `DashboardViewModel` builds a fixed demo string for Dashboard and AI Studio. Game context validation remains planned.
- Draft: `IPromptEngine`, `PromptContext`, `TaskBrief`.
- Next: extract deterministic brief creation into an application service, include verified adapter capabilities and surface open questions. Store provenance/version of instructions used.
- Acceptance: tests verify missing game/version constraints remain questions and user text cannot inject permissions or claim unsupported capabilities.
