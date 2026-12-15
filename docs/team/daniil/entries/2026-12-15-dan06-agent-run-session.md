# DAN-06 — Provider run/session contract

- Date: 2026-12-15
- Task owner: Daniil, confirmed in chat.
- Status: REVIEW; joint review is pending.
- Authorship: contract and documentation prepared in the assistant session; no human authorship is claimed for these edits.

## Decisions and changes

- The AI Agent Manager owns run IDs and state transitions. Accepted runs move through queued/running and may await approval; terminal states are immutable.
- Session events are a single-consumer, one-shot stream. The manager assigns per-run sequence numbers starting at 1; exactly one terminal event precedes stream end. `Completion` is authoritative and resolves after stream completion.
- Cancellation is cooperative and idempotent through `CancelAsync`. A `StartAsync` cancellation token cancels admission only; detaching an event consumer does not stop the run. Unconfirmed provider stop is reported as a typed failure.
- Expected errors use `AgentFailureCode`, retryability and safe host-authored messages. Raw provider payloads, exception text, credentials and tool arguments are excluded from user-facing events and diagnostics.
- Resume/replay is deferred. Durable, redacted run/event persistence and retention limits are prerequisites to production provider execution.

Updated the shared C# contract, AI module/integration docs, and SQLite schema draft with per-run event sequence and failure metadata. No runtime provider or persistence implementation was added.

## Review and checks

- Joint review is pending because this is a shared provider/session contract.
- `dotnet build Modnex.slnx --no-restore`: passed, 0 warnings and 0 errors.
- SQLite schema draft: applied successfully to an in-memory SQLite database using Python `sqlite3`.
- `git diff --check`: passed (Git emitted only line-ending conversion warnings for edited files).
- No tests run.

## Remaining work

- Joint reviewers confirm event ordering/terminal semantics, cancellation behavior, error taxonomy and persistence gate.
- Implement persistence, redaction, retention and denial/failure/cancellation tests before enabling a production provider.
