# UI and UX

## Information architecture

The shell exposes Dashboard, Games, Projects, AI Studio, AI Agents, Skills, Settings and Documentation. Each section has a dedicated view and view model. Use the sidebar, Tab and Enter or Ctrl+1 through Ctrl+8 in sidebar order. Switching sections returns the content area to the top and preserves session state.

Dashboard shows the session project count, three most recent projects and three most recent activity entries. **View all** opens Projects. Dashboard and AI Studio share the idea text and local demo brief preview.

The sidebar creation button and the Minecraft card open the same Projects form. Submitting by button or Enter trims the name and rejects empty names and case-insensitive duplicates. A successful submission adds the project to the top of the session list and updates Dashboard. Closing the launcher clears the session.

**Projects → Assets** opens that project's [manifest](modules/asset-pipeline.md). Aetherguard Armor contains three example records. Other projects start empty. Expand a record to inspect hashes and processing steps. **Edit manifest** accepts JSON and **Insert sample** fills an untouched empty manifest. **Apply to session** replaces the records after validation. **Cancel** discards the draft. Returning to the same project preserves unfinished edits until the launcher closes.

Games matches a trimmed, case-insensitive substring against names in the [registry](modules/game-registry.md). An unmatched query shows an empty state. Clearing the query restores the cards. Games, the Projects form and the shared demo brief display the [planned Forge target](reviews/VOV-03-minecraft-target.md).

Entering Games checks Build, Test and Install independently. Edit the game or Forge version and select **Check compatibility** to compare another combination. Edits clear previous results. **Reset versions** restores the catalog target and checks it again. The card offers **Create project** only for the original Minecraft target. Comparison never changes a draft, detects an installation or runs a pipeline operation.

## Planning a mod

1. Enter an idea on Dashboard or in AI Studio. Optionally select a session project. **Unassign** removes the association without deleting the project.
2. Expand **Edit brief details** for a title, goal, requirements, user constraints, acceptance criteria, questions and answers. Target and integration limits remain read-only. A blank idea shows an error.
3. Choose a preferred provider in AI Agents or Settings. Search Skills by name or description and include sample topics. Only the provider and topic names appear in the preview. The launcher sends no requests and loads no skill instructions.
4. Select **Generate demo brief**. Changing a field, project, provider or selected skill clears the current preview. AI Studio keeps the five most recent previews in the window. These local revisions carry no approval or execution rights. No agent run log exists yet.

Settings controls compact navigation, recent activity and the preferred provider for this session. Restoring defaults keeps project data intact. Dark appearance and English labels are fixed. Workspace selection and persistent settings are unavailable.

Documentation searches guide titles, descriptions, section names and filenames. Each entry opens a relevant section and includes a readable copy of the Markdown file embedded at build time.

## Design system

The launcher defines its dark palette and common icons in `App.axaml`. Use the shared styles in `Styles/Controls.axaml` for cards, headings, captions, text boxes, primary actions, links and navigation. The sidebar highlights the current section. Below 1050 logical pixels it collapses to icons with tooltips. Preserve keyboard focus and text labels for status.

## Page intent

- **Dashboard:** recent projects, game coverage, provider readiness, activity and new project action.
- **Games:** searchable library, truthful capability status, manual registration, game detail/version view.
- **Projects:** create/edit project metadata and open workspace.
- **AI Studio:** prompt, context selection, generated brief preview, provider identity/availability, task history, consent and run log.
- **AI Agents:** provider configuration and diagnostics; never display a connected state without verification.
- **Skills:** searchable skills with source/version/scope and enablement state.
- **Settings:** appearance, locale, project root and provider preferences.
- **Documentation:** embedded project guide and links to full docs.

## State language

Use distinct labels for Sample, Planned, Unavailable, Ready, Running, Needs approval, Failed, and Complete. “Complete” requires recorded evidence. Keep destructive or external actions behind explicit review. No elaborate animation is needed for this foundation; motion must respect reduced-motion preferences.
