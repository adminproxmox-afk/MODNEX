# Prompt Engine

- Owner: Daniil.
- Current: `AiStudioViewModel` formats editable local previews shared with Dashboard. The UI stores five demo revisions. Game context validation and the prompt engine remain planned.
- Draft: `IPromptEngine`, `PromptContext`, `TaskBrief`.
- Next: extract deterministic brief creation into an application service, include verified adapter capabilities and surface open questions. Store provenance/version of instructions used.
- Acceptance: tests verify missing game/version constraints remain questions and user text cannot inject permissions or claim unsupported capabilities.
