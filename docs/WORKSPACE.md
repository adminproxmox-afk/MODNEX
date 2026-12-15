# Workspace management

The current shell uses in-memory sample project names and creates no folders. A future Workspace Manager owns explicit project roots, safe path resolution, manifests, artifact indexing, and cleanup policy.

Ask the user to choose a root. Keep generated artifacts under a project-specific directory and pass agents the minimum required paths. Reject traversal, links escaping the root, device paths, and ambiguous relative paths. Track file changes and hashes so users can inspect diffs. Never overwrite existing files without a reviewable plan and backup. Workspace deletion must not silently delete arbitrary user-selected source content.

Per-run context should contain the selected game/version, approved task brief, allowed files/tools, skills with provenance, and run ID. Define storage limits, cleanup/retention, export, and crash recovery before real execution.
