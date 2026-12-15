-- MODARA schema proposal aligned with the reviewed contract draft. Not applied by the application.
-- Future migrations are ordered SQL resources; PRAGMA user_version is the schema version source of truth.
PRAGMA foreign_keys = ON;

CREATE TABLE games (
    game_key TEXT PRIMARY KEY,
    display_name TEXT NOT NULL,
    metadata_json TEXT NOT NULL DEFAULT '{}',
    catalog_status TEXT NOT NULL DEFAULT 'planned',
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

-- Canonical root remains local and is never sent to an AI provider or exported in a brief.
CREATE TABLE workspaces (
    workspace_id TEXT PRIMARY KEY,
    canonical_root TEXT NOT NULL,
    display_path TEXT NOT NULL,
    availability TEXT NOT NULL CHECK (availability IN ('available','missing','inaccessible')),
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE TABLE game_installations (
    installation_id TEXT PRIMARY KEY,
    game_key TEXT NOT NULL REFERENCES games(game_key),
    user_selected_path TEXT NOT NULL,
    observed_target_json TEXT,
    display_name TEXT NOT NULL,
    evidence_source TEXT NOT NULL,
    detected_at_utc TEXT NOT NULL
);

CREATE TABLE projects (
    project_id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    game_key TEXT NOT NULL REFERENCES games(game_key),
    -- Edition, exact game version, and loader selection; game_key is normalized separately.
    target_details_json TEXT NOT NULL,
    description TEXT NOT NULL DEFAULT '',
    workspace_id TEXT REFERENCES workspaces(workspace_id),
    status TEXT NOT NULL,
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE TABLE capability_reports (
    report_id TEXT PRIMARY KEY,
    project_id TEXT REFERENCES projects(project_id),
    game_key TEXT NOT NULL REFERENCES games(game_key),
    target_details_json TEXT NOT NULL,
    operation TEXT NOT NULL CHECK (operation IN ('build','test','install')),
    support_state TEXT NOT NULL CHECK (support_state IN ('unknown','planned','partial','verified','unsupported')),
    adapter_version TEXT NOT NULL,
    schema_version TEXT NOT NULL,
    checked_at_utc TEXT NOT NULL,
    report_json TEXT NOT NULL
);

CREATE TABLE brief_snapshots (
    brief_id TEXT NOT NULL,
    revision INTEGER NOT NULL CHECK (revision > 0),
    project_id TEXT NOT NULL REFERENCES projects(project_id),
    schema_version TEXT NOT NULL,
    prompt_engine_version TEXT NOT NULL,
    content_hash TEXT NOT NULL,
    approval_id TEXT NOT NULL,
    approved_at_utc TEXT NOT NULL,
    brief_json TEXT NOT NULL,
    resolved_context_json TEXT NOT NULL,
    created_at_utc TEXT NOT NULL,
    PRIMARY KEY (brief_id, revision),
    UNIQUE (project_id, content_hash)
);

CREATE TABLE agent_runs (
    run_id TEXT PRIMARY KEY,
    project_id TEXT NOT NULL REFERENCES projects(project_id),
    workspace_id TEXT NOT NULL REFERENCES workspaces(workspace_id),
    brief_id TEXT NOT NULL,
    brief_revision INTEGER NOT NULL,
    brief_content_hash TEXT NOT NULL,
    provider_key TEXT NOT NULL,
    provider_version TEXT,
    state TEXT NOT NULL,
    started_at_utc TEXT NOT NULL,
    completed_at_utc TEXT,
    outcome_summary TEXT,
    failure_json TEXT,
    FOREIGN KEY (brief_id, brief_revision) REFERENCES brief_snapshots(brief_id, revision)
);

CREATE TABLE agent_events (
    event_id TEXT PRIMARY KEY,
    run_id TEXT NOT NULL REFERENCES agent_runs(run_id) ON DELETE CASCADE,
    sequence_number INTEGER NOT NULL CHECK (sequence_number > 0),
    occurred_at_utc TEXT NOT NULL,
    kind TEXT NOT NULL,
    safe_message TEXT NOT NULL,
    failure_json TEXT,
    sanitized_payload_json TEXT,
    UNIQUE (run_id, sequence_number)
);

CREATE TABLE operations (
    operation_id TEXT PRIMARY KEY,
    project_id TEXT NOT NULL REFERENCES projects(project_id),
    run_id TEXT REFERENCES agent_runs(run_id),
    workspace_id TEXT REFERENCES workspaces(workspace_id),
    game_key TEXT REFERENCES games(game_key),
    kind TEXT NOT NULL,
    target_details_json TEXT,
    input_digest TEXT,
    status TEXT NOT NULL,
    started_at_utc TEXT NOT NULL,
    finished_at_utc TEXT,
    result_json TEXT
);

CREATE TABLE operation_approvals (
    approval_id TEXT PRIMARY KEY,
    operation_id TEXT NOT NULL REFERENCES operations(operation_id),
    run_id TEXT REFERENCES agent_runs(run_id),
    operation_kind TEXT NOT NULL,
    request_digest TEXT NOT NULL,
    status TEXT NOT NULL CHECK (status IN ('approved','denied','expired','consumed')),
    expires_at_utc TEXT,
    decided_at_utc TEXT NOT NULL,
    rationale TEXT
);

CREATE TABLE operation_journal (
    journal_id TEXT PRIMARY KEY,
    operation_id TEXT NOT NULL REFERENCES operations(operation_id),
    run_id TEXT REFERENCES agent_runs(run_id),
    actor TEXT NOT NULL,
    operation_kind TEXT NOT NULL,
    request_digest TEXT NOT NULL,
    outcome TEXT NOT NULL,
    occurred_at_utc TEXT NOT NULL,
    safe_details_json TEXT
);

CREATE TABLE artifacts (
    artifact_id TEXT PRIMARY KEY,
    project_id TEXT NOT NULL REFERENCES projects(project_id),
    operation_id TEXT REFERENCES operations(operation_id),
    run_id TEXT REFERENCES agent_runs(run_id),
    kind TEXT NOT NULL,
    workspace_relative_path TEXT NOT NULL,
    sha256 TEXT NOT NULL,
    size_bytes INTEGER NOT NULL CHECK (size_bytes >= 0),
    created_at_utc TEXT NOT NULL,
    UNIQUE (project_id, artifact_id)
);

CREATE TABLE skills (
    skill_id TEXT NOT NULL,
    version TEXT NOT NULL,
    source TEXT NOT NULL,
    content_sha256 TEXT NOT NULL,
    trust_state TEXT NOT NULL CHECK (trust_state IN ('unknown','reviewed','trusted','rejected')),
    enabled INTEGER NOT NULL DEFAULT 0 CHECK (enabled IN (0,1)),
    manifest_json TEXT NOT NULL,
    PRIMARY KEY (skill_id, version, source)
);

CREATE TABLE preferences (
    preference_key TEXT PRIMARY KEY,
    value_json TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE INDEX ix_projects_status ON projects(status);
CREATE INDEX ix_runs_project_started ON agent_runs(project_id, started_at_utc);
CREATE INDEX ix_events_run_sequence ON agent_events(run_id, sequence_number);
CREATE INDEX ix_operations_project_started ON operations(project_id, started_at_utc);
