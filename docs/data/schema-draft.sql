-- MODARA schema proposal only. Not applied by the application.
PRAGMA foreign_keys = ON;

CREATE TABLE schema_migrations (
    version TEXT PRIMARY KEY,
    applied_at TEXT NOT NULL
);

CREATE TABLE games (
    game_key TEXT PRIMARY KEY,
    display_name TEXT NOT NULL,
    edition TEXT,
    metadata_json TEXT NOT NULL DEFAULT '{}',
    support_status TEXT NOT NULL DEFAULT 'planned'
        CHECK (support_status IN ('planned','partial','verified','unavailable')),
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);

CREATE TABLE game_installations (
    id TEXT PRIMARY KEY,
    game_key TEXT NOT NULL REFERENCES games(game_key),
    user_selected_path TEXT NOT NULL,
    version TEXT,
    detected_at TEXT,
    detection_source TEXT NOT NULL DEFAULT 'user-selected'
);

CREATE TABLE projects (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    game_key TEXT NOT NULL REFERENCES games(game_key),
    description TEXT NOT NULL DEFAULT '',
    workspace_path TEXT NOT NULL,
    status TEXT NOT NULL,
    created_at TEXT NOT NULL,
    updated_at TEXT NOT NULL
);

CREATE TABLE agent_runs (
    id TEXT PRIMARY KEY,
    project_id TEXT NOT NULL REFERENCES projects(id),
    provider_key TEXT NOT NULL,
    provider_version TEXT,
    state TEXT NOT NULL,
    brief_json TEXT NOT NULL,
    started_at TEXT,
    completed_at TEXT,
    outcome_summary TEXT
);

CREATE TABLE agent_events (
    id TEXT PRIMARY KEY,
    run_id TEXT NOT NULL REFERENCES agent_runs(id) ON DELETE CASCADE,
    occurred_at TEXT NOT NULL,
    kind TEXT NOT NULL,
    message TEXT NOT NULL,
    sanitized_payload_json TEXT
);

CREATE TABLE artifacts (
    id TEXT PRIMARY KEY,
    project_id TEXT NOT NULL REFERENCES projects(id),
    run_id TEXT REFERENCES agent_runs(id),
    relative_path TEXT NOT NULL,
    kind TEXT NOT NULL,
    sha256 TEXT,
    size_bytes INTEGER,
    provenance_json TEXT NOT NULL DEFAULT '{}',
    created_at TEXT NOT NULL,
    UNIQUE(project_id, relative_path)
);

CREATE TABLE skills (
    skill_id TEXT NOT NULL,
    version TEXT NOT NULL,
    source TEXT NOT NULL,
    trust_state TEXT NOT NULL,
    enabled INTEGER NOT NULL DEFAULT 0 CHECK (enabled IN (0,1)),
    manifest_json TEXT NOT NULL,
    PRIMARY KEY(skill_id, version, source)
);

CREATE TABLE preferences (
    preference_key TEXT PRIMARY KEY,
    value_json TEXT NOT NULL,
    updated_at TEXT NOT NULL
);

CREATE INDEX ix_projects_game_status ON projects(game_key, status);
CREATE INDEX ix_runs_project_started ON agent_runs(project_id, started_at);
CREATE INDEX ix_events_run_time ON agent_events(run_id, occurred_at);
