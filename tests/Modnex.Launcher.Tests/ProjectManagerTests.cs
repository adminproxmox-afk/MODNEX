using Microsoft.Data.Sqlite;
using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.Core.Projects;
using Modnex.Launcher.Infrastructure.Data;
using Xunit;

namespace Modnex.Launcher.Tests;

public sealed class ProjectManagerTests
{
    [Fact]
    public async Task CreateListAndGetPersistProjectsAcrossDatabaseInstances()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var databasePath = Path.Combine(root, "modara.db");
            var logger = new TestLogger();
            var manager = CreateManager(databasePath, logger);
            var created = await manager.CreateAsync(new CreateProjectRequest(
                "  Aetherguard Armor  ", IncompleteTarget(), "  First version  ", null), TestContext.Current.CancellationToken);

            Assert.Equal("Aetherguard Armor", created.Name);
            Assert.Equal("First version", created.Description);
            Assert.Equal(ProjectStatus.Draft, created.Status);

            var reopenedManager = CreateManager(databasePath, logger);
            Assert.Equal(created, await reopenedManager.GetAsync(created.Id, TestContext.Current.CancellationToken));
            Assert.Equal([created], await reopenedManager.ListAsync(TestContext.Current.CancellationToken));
        }
        finally
        {
            DeleteTemporaryDirectory(root);
        }
    }

    [Fact]
    public async Task DuplicateNamesAreRejectedCaseAndUnicodeInsensitive()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var manager = CreateManager(Path.Combine(root, "modara.db"), new TestLogger());
            await manager.CreateAsync(new CreateProjectRequest("Café Mod", IncompleteTarget(), "", null), TestContext.Current.CancellationToken);

            await Assert.ThrowsAsync<DuplicateProjectNameException>(() => manager.CreateAsync(
                new CreateProjectRequest("Cafe\u0301 mod", IncompleteTarget(), "", null), TestContext.Current.CancellationToken));
            Assert.Single(await manager.ListAsync(TestContext.Current.CancellationToken));
        }
        finally
        {
            DeleteTemporaryDirectory(root);
        }
    }

    [Fact]
    public async Task MetadataUpdatePreservesIdentityAndCreationTimeAndStatusTransitionsAreEnforced()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var workspaceId = Guid.NewGuid();
            var manager = CreateManager(Path.Combine(root, "modara.db"), new TestLogger(), new AvailableWorkspaceManager(workspaceId));
            var created = await manager.CreateAsync(new CreateProjectRequest("Armor", IncompleteTarget(), "Draft", workspaceId), TestContext.Current.CancellationToken);
            await Assert.ThrowsAsync<ProjectManagerException>(() => manager.TransitionStatusAsync(
                created.Id, ProjectStatus.Planning, TestContext.Current.CancellationToken));

            var updated = await manager.UpdateMetadataAsync(created.Id,
                new UpdateProjectMetadataRequest("Armor Rework", CompleteTarget(), "Updated", workspaceId), TestContext.Current.CancellationToken);
            Assert.Equal(created.Id, updated.Id);
            Assert.Equal(created.CreatedAt, updated.CreatedAt);
            Assert.Equal("Updated", updated.Description);

            var planning = await manager.TransitionStatusAsync(created.Id, ProjectStatus.Planning, TestContext.Current.CancellationToken);
            Assert.Equal(ProjectStatus.Planning, planning.Status);
            var inProgress = await manager.TransitionStatusAsync(created.Id, ProjectStatus.InProgress, TestContext.Current.CancellationToken);
            Assert.Equal(ProjectStatus.InProgress, inProgress.Status);
            await Assert.ThrowsAsync<ProjectManagerException>(() => manager.UpdateMetadataAsync(created.Id,
                new UpdateProjectMetadataRequest("Move workspace", CompleteTarget(), "", null), TestContext.Current.CancellationToken));
            var buildFailed = await manager.TransitionStatusAsync(created.Id, ProjectStatus.BuildFailed, TestContext.Current.CancellationToken);
            Assert.Equal(ProjectStatus.BuildFailed, buildFailed.Status);
            await manager.TransitionStatusAsync(created.Id, ProjectStatus.InProgress, TestContext.Current.CancellationToken);
            var readyForReview = await manager.TransitionStatusAsync(created.Id, ProjectStatus.ReadyForReview, TestContext.Current.CancellationToken);
            Assert.Equal(ProjectStatus.ReadyForReview, readyForReview.Status);
            var installed = await manager.TransitionStatusAsync(created.Id, ProjectStatus.Installed, TestContext.Current.CancellationToken);
            Assert.Equal(ProjectStatus.Installed, installed.Status);
            var archived = await manager.TransitionStatusAsync(created.Id, ProjectStatus.Archived, TestContext.Current.CancellationToken);
            Assert.Equal(ProjectStatus.Archived, archived.Status);
            await Assert.ThrowsAsync<ProjectManagerException>(() => manager.UpdateMetadataAsync(created.Id,
                new UpdateProjectMetadataRequest("Cannot edit", CompleteTarget(), "", null), TestContext.Current.CancellationToken));
        }
        finally
        {
            DeleteTemporaryDirectory(root);
        }
    }

    [Fact]
    public async Task InvalidMetadataAndUnavailableWorkspaceAreRejectedBeforeSave()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var manager = CreateManager(Path.Combine(root, "modara.db"), new TestLogger());
            var invalid = await Assert.ThrowsAsync<ProjectValidationException>(() => manager.CreateAsync(
                new CreateProjectRequest(" ", CompleteTarget() with { Loader = new LoaderSelection(LoaderState.Selected) }, "", null),
                TestContext.Current.CancellationToken));
            Assert.Contains("name_length_invalid", invalid.Errors);
            Assert.Contains("loader_key_required", invalid.Errors);

            var invalidGameKey = await Assert.ThrowsAsync<ProjectValidationException>(() => manager.CreateAsync(
                new CreateProjectRequest("Invalid key", CompleteTarget() with { GameKey = "minecraft key" }, "", null), TestContext.Current.CancellationToken));
            Assert.Contains("game_key_invalid", invalidGameKey.Errors);

            var longDescription = await Assert.ThrowsAsync<ProjectValidationException>(() => manager.CreateAsync(
                new CreateProjectRequest("Long description", CompleteTarget(), new string('x', 4001), null), TestContext.Current.CancellationToken));
            Assert.Contains("description_too_long", longDescription.Errors);

            await Assert.ThrowsAsync<ProjectManagerException>(() => manager.CreateAsync(
                new CreateProjectRequest("Has workspace", CompleteTarget(), "", Guid.NewGuid()), TestContext.Current.CancellationToken));
            Assert.Empty(await manager.ListAsync(TestContext.Current.CancellationToken));

            var draft = await manager.CreateAsync(new CreateProjectRequest("Draft", CompleteTarget(), "", null), TestContext.Current.CancellationToken);
            await manager.TransitionStatusAsync(draft.Id, ProjectStatus.Planning, TestContext.Current.CancellationToken);
            await Assert.ThrowsAsync<ProjectManagerException>(() => manager.TransitionStatusAsync(
                draft.Id, ProjectStatus.InProgress, TestContext.Current.CancellationToken));
        }
        finally
        {
            DeleteTemporaryDirectory(root);
        }
    }

    [Fact]
    public async Task SqliteWriteFailureIsReturnedAsSafeStorageError()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var logger = new TestLogger();
            var database = new SqliteDatabase(Path.Combine(root, "modara.db"), logger);
            database.Initialize(TestContext.Current.CancellationToken);
            using (var connection = database.OpenConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "DROP TABLE projects;";
                command.ExecuteNonQuery();
            }
            var manager = new ProjectManager(new SqliteProjectRepository(database));

            var exception = await Assert.ThrowsAsync<ProjectManagerException>(() => manager.CreateAsync(
                new CreateProjectRequest("Storage failure", CompleteTarget(), "", null), TestContext.Current.CancellationToken));
            Assert.Equal("The project could not be read from or saved to local storage.", exception.Message);
            Assert.NotNull(exception.InnerException);
            var readException = await Assert.ThrowsAsync<ProjectManagerException>(() => manager.ListAsync(TestContext.Current.CancellationToken));
            Assert.Equal(exception.Message, readException.Message);
        }
        finally
        {
            DeleteTemporaryDirectory(root);
        }
    }

    [Fact]
    public async Task StaleMetadataAndStatusWritesCannotOverwriteNewerProjectState()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var database = new SqliteDatabase(Path.Combine(root, "modara.db"), new TestLogger());
            database.Initialize(TestContext.Current.CancellationToken);
            var repository = new SqliteProjectRepository(database);
            var manager = new ProjectManager(repository);
            var original = await manager.CreateAsync(new CreateProjectRequest("Original", CompleteTarget(), "", null), TestContext.Current.CancellationToken);
            var current = await manager.UpdateMetadataAsync(original.Id,
                new UpdateProjectMetadataRequest("Current", CompleteTarget(), "newer", null), TestContext.Current.CancellationToken);

            var staleMetadata = await repository.UpdateMetadataAsync(original with
            {
                Name = "Stale write",
                UpdatedAt = original.UpdatedAt.AddSeconds(1)
            }, original.Status, original.UpdatedAt, TestContext.Current.CancellationToken);
            var staleStatus = await repository.UpdateStatusAsync(original.Id, original.Status, original.UpdatedAt,
                ProjectStatus.Archived, original.UpdatedAt.AddSeconds(2), TestContext.Current.CancellationToken);

            Assert.Null(staleMetadata);
            Assert.Null(staleStatus);
            Assert.Equal(current, await manager.GetAsync(original.Id, TestContext.Current.CancellationToken));
        }
        finally
        {
            DeleteTemporaryDirectory(root);
        }
    }

    [Fact]
    public void FailedMigrationRollsBackAndPreservesVerifiedBackup()
    {
        var root = CreateTemporaryDirectory();
        try
        {
            var databasePath = Path.Combine(root, "modara.db");
            var logger = new TestLogger();
            new SqliteDatabase(databasePath, logger, SqliteDatabase.Migrations.Take(1).ToArray()).Initialize(TestContext.Current.CancellationToken);
            using (var connection = new SqliteDatabase(databasePath, logger).OpenConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "CREATE INDEX ix_projects_workspace_status ON projects(workspace_id, status);";
                command.ExecuteNonQuery();
            }

            var migrationError = Assert.Throws<LauncherDatabaseException>(() =>
                new SqliteDatabase(databasePath, logger).Initialize(TestContext.Current.CancellationToken));
            Assert.Contains("verified backup", migrationError.Message, StringComparison.OrdinalIgnoreCase);

            using var verify = new SqliteDatabase(databasePath, logger).OpenConnection();
            using var versionCommand = verify.CreateCommand();
            versionCommand.CommandText = "PRAGMA user_version;";
            Assert.Equal(1L, (long)versionCommand.ExecuteScalar()!);
            using var indexCommand = verify.CreateCommand();
            indexCommand.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'index' AND name = 'ix_projects_game_key';";
            Assert.Equal(0L, (long)indexCommand.ExecuteScalar()!);

            var backups = Directory.GetFiles(Path.Combine(root, "backups"), "migration-*.db");
            Assert.Single(backups);
            using var backup = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = backups[0], Pooling = false }.ToString());
            backup.Open();
            using var integrity = backup.CreateCommand();
            integrity.CommandText = "PRAGMA integrity_check;";
            Assert.Equal("ok", integrity.ExecuteScalar());
        }
        finally
        {
            DeleteTemporaryDirectory(root);
        }
    }

    private static ProjectManager CreateManager(string path, IAppLogger logger, IWorkspaceManager? workspaceManager = null)
    {
        var database = new SqliteDatabase(path, logger);
        database.Initialize();
        return new ProjectManager(new SqliteProjectRepository(database), workspaceManager);
    }

    private static GameTarget IncompleteTarget() => new("minecraft", null, null, new LoaderSelection(LoaderState.Unspecified));
    private static GameTarget CompleteTarget() => new("minecraft", "java", "1.21.1", new LoaderSelection(LoaderState.Selected, "fabric", "0.16"));

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "MODARA-project-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static void DeleteTemporaryDirectory(string root)
    {
        Directory.Delete(root, recursive: true);
    }

    private sealed class TestLogger : IAppLogger
    {
        public void Info(string message, IReadOnlyDictionary<string, object?>? properties = null) { }
        public void Warning(string message, IReadOnlyDictionary<string, object?>? properties = null) { }
        public void Error(string message, Exception? exception = null, IReadOnlyDictionary<string, object?>? properties = null) { }
    }

    private sealed class AvailableWorkspaceManager(Guid availableWorkspaceId) : IWorkspaceManager
    {
        public Task<WorkspaceBinding> BindAsync(BindWorkspaceRequest request, CancellationToken cancellationToken) =>
            Task.FromResult(new WorkspaceBinding(availableWorkspaceId, request.UserSelectedPath, WorkspaceAvailability.Available));

        public Task<WorkspaceBinding?> GetBindingAsync(Guid workspaceId, CancellationToken cancellationToken) =>
            Task.FromResult<WorkspaceBinding?>(workspaceId == availableWorkspaceId
                ? new WorkspaceBinding(workspaceId, "workspace", WorkspaceAvailability.Available)
                : null);

        public Task<WorkspaceFileOperationResult> ExecuteFileOperationAsync(WorkspaceFileOperationRequest request, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
