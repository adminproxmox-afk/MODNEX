CREATE TABLE projects (
    project_id TEXT NOT NULL PRIMARY KEY,
    name TEXT NOT NULL,
    normalized_name TEXT NOT NULL UNIQUE,
    game_key TEXT NOT NULL,
    target_details_json TEXT NOT NULL,
    description TEXT NOT NULL,
    workspace_id TEXT NULL,
    status TEXT NOT NULL CHECK (status IN (
        'Draft', 'Planning', 'InProgress', 'BuildFailed',
        'ReadyForReview', 'Installed', 'Archived'
    )),
    created_at_utc TEXT NOT NULL,
    updated_at_utc TEXT NOT NULL
);

CREATE INDEX ix_projects_status ON projects(status);
CREATE INDEX ix_projects_updated ON projects(updated_at_utc DESC, project_id);
