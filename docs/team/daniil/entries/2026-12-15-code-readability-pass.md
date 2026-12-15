# Code readability pass

- Date: 2026-12-15
- Requested by Daniil.
- Authorship: formatting edits prepared in the assistant session; no human authorship is claimed.
- Scope: existing C# formatting cleanup only. No new product task, feature, dependency, or behavior change.

## Changes

Ran `dotnet format Modnex.slnx --no-restore`. It corrected multiline switch-expression layout and command attribute placement in `MainViewModel`, removed trailing whitespace in `ViewLocator`, and expanded a test record initializer for readability.

## Verification

- `dotnet test --solution Modnex.slnx --no-restore`: passed, 13 succeeded, 0 failed, 0 skipped.
- `dotnet format Modnex.slnx --verify-no-changes --no-restore`: passed.
- `git diff --check`: passed; Git reported only LF-to-CRLF conversion notices for edited text files.

No other runtime changes were needed in this bounded cleanup pass.
