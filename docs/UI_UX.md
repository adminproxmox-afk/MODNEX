# UI and UX

## Information architecture

The shell exposes Dashboard, Games, Projects, AI Studio, AI Agents, Skills, Settings and Documentation. Current UI is a single dashboard-shaped shell: sidebar selections update the page heading/description, but dedicated page workflows are not yet implemented. The quick brief is a local demonstration.

## Design system

Dark charcoal canvas, slightly lifted panels, violet primary action, muted secondary text, compact labels, restrained rounded corners, and text-plus-symbol navigation. Preserve clear keyboard focus, scalable layout, contrast, and minimum window sizing. Avoid relying on color alone for status. Responsive behavior should prioritize the main work area and allow the sidebar to collapse on narrow windows.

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
