# PROJ-01 — Dashboard and Projects integration

- Date: 2026-12-15
- Task owner: Daniil, confirmed in chat; Vova owns the UI module.
- Human authorship: integration edits and this record prepared in assistant session at Daniil's request; no human code authorship is claimed.
- Status: implemented and verified; shared review pending Vova.

## Changes

- Passed the runtime `IProjectManager` into `MainViewModel`.
- Replaced in-memory project strings with loaded `ModProject` rows on the Dashboard and Projects page. The dashboard count is dynamic and both pages have empty states.
- Added local draft create, project selection, name/description update and list refresh actions. Duplicate, validation, storage, loading and update errors are shown as safe status text.
- Kept non-project sections labeled as illustrative. New projects use the current `minecraft` demo catalog key with an incomplete target and remain Draft.
- Workspace selection and project folder creation are not exposed; execution cannot start without an available workspace binding.
- Shared task `PROJ-01` is set to REVIEW and awaits Vova's review of the UI integration.

## Checks

- `dotnet build Modnex.slnx` — succeeded, 0 warnings and 0 errors.
- `dotnet test --solution Modnex.slnx --no-restore` — passed 13, failed 0, including two view-model integration tests.
- `git diff --check` — succeeded; Git emitted only expected LF-to-CRLF working-copy notices.

## Remaining work

- Vova review and any requested UI refinements.
- Workspace Manager persistence/binding and a forward migration to add its relational constraint.
- Broader page separation, responsive and keyboard accessibility review under UI-01.
