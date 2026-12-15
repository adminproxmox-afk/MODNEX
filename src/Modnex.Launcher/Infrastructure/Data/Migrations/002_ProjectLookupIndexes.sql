CREATE INDEX ix_projects_game_key ON projects(game_key);
CREATE INDEX ix_projects_workspace_status ON projects(workspace_id, status);
