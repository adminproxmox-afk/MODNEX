using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.Core.Projects;

namespace Modnex.Launcher.Infrastructure.Data;

/// <summary>Parameterized SQLite storage for project metadata. SQLite calls are synchronous; run through the thread pool.</summary>
public sealed class SqliteProjectRepository(SqliteDatabase database) : IProjectRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public Task<ModProject> CreateAsync(ModProject project, CancellationToken cancellationToken) => Task.Run(() =>
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO projects (
                project_id, name, normalized_name, game_key, target_details_json,
                description, workspace_id, status, created_at_utc, updated_at_utc)
            VALUES ($id, $name, $normalizedName, $gameKey, $target, $description,
                $workspaceId, $status, $createdAt, $updatedAt);
            """;
        AddProjectParameters(command, project);
        command.ExecuteNonQuery();
        return project;
    }, cancellationToken);

    public Task<ModProject?> GetAsync(Guid projectId, CancellationToken cancellationToken) => Task.Run(() =>
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM projects WHERE project_id = $id;";
        command.Parameters.AddWithValue("$id", projectId.ToString("D"));
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadProject(reader) : null;
    }, cancellationToken);

    public Task<IReadOnlyList<ModProject>> ListAsync(CancellationToken cancellationToken) => Task.Run<IReadOnlyList<ModProject>>(() =>
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM projects ORDER BY updated_at_utc DESC, project_id;";
        using var reader = command.ExecuteReader();
        var projects = new List<ModProject>();
        while (reader.Read())
            projects.Add(ReadProject(reader));
        return projects;
    }, cancellationToken);

    public Task<ModProject?> UpdateMetadataAsync(ModProject project, ProjectStatus expectedStatus, DateTimeOffset expectedUpdatedAt, CancellationToken cancellationToken) => Task.Run(() =>
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE projects SET name = $name, normalized_name = $normalizedName,
                game_key = $gameKey, target_details_json = $target, description = $description,
                workspace_id = $workspaceId, updated_at_utc = $updatedAt
            WHERE project_id = $id AND status = $expectedStatus AND updated_at_utc = $expectedUpdatedAt;
            """;
        AddProjectParameters(command, project);
        command.Parameters.AddWithValue("$expectedStatus", expectedStatus.ToString());
        command.Parameters.AddWithValue("$expectedUpdatedAt", expectedUpdatedAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture));
        return command.ExecuteNonQuery() == 1 ? project : null;
    }, cancellationToken);

    public Task<ModProject?> UpdateStatusAsync(Guid projectId, ProjectStatus expectedStatus, DateTimeOffset expectedUpdatedAt,
        ProjectStatus status, DateTimeOffset updatedAt, CancellationToken cancellationToken) => Task.Run(() =>
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE projects SET status = $status, updated_at_utc = $updatedAt
            WHERE project_id = $id AND status = $expectedStatus AND updated_at_utc = $expectedUpdatedAt;
            """;
        command.Parameters.AddWithValue("$expectedStatus", expectedStatus.ToString());
        command.Parameters.AddWithValue("$expectedUpdatedAt", expectedUpdatedAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$status", status.ToString());
        command.Parameters.AddWithValue("$updatedAt", updatedAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$id", projectId.ToString("D"));
        if (command.ExecuteNonQuery() != 1)
            return null;
        return ReadById(connection, projectId);
    }, cancellationToken);

    private static ModProject? ReadById(SqliteConnection connection, Guid id)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM projects WHERE project_id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString("D"));
        using var reader = command.ExecuteReader();
        return reader.Read() ? ReadProject(reader) : null;
    }

    private static void AddProjectParameters(SqliteCommand command, ModProject project)
    {
        command.Parameters.AddWithValue("$id", project.Id.ToString("D"));
        command.Parameters.AddWithValue("$name", project.Name);
        command.Parameters.AddWithValue("$normalizedName", NormalizeName(project.Name));
        command.Parameters.AddWithValue("$gameKey", project.Target.GameKey);
        command.Parameters.AddWithValue("$target", JsonSerializer.Serialize(project.Target, JsonOptions));
        command.Parameters.AddWithValue("$description", project.Description);
        command.Parameters.AddWithValue("$workspaceId", project.WorkspaceId?.ToString("D") is { } workspaceId ? workspaceId : DBNull.Value);
        command.Parameters.AddWithValue("$status", project.Status.ToString());
        command.Parameters.AddWithValue("$createdAt", project.CreatedAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$updatedAt", project.UpdatedAt.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture));
    }

    private static ModProject ReadProject(SqliteDataReader reader)
    {
        var target = JsonSerializer.Deserialize<GameTarget>(reader.GetString(reader.GetOrdinal("target_details_json")), JsonOptions)
            ?? throw new InvalidDataException("A stored project target is empty.");
        var workspaceIdOrdinal = reader.GetOrdinal("workspace_id");
        Guid? workspaceId = reader.IsDBNull(workspaceIdOrdinal) ? null : Guid.Parse(reader.GetString(workspaceIdOrdinal));
        return new ModProject(
            Guid.Parse(reader.GetString(reader.GetOrdinal("project_id"))),
            reader.GetString(reader.GetOrdinal("name")),
            target,
            reader.GetString(reader.GetOrdinal("description")),
            workspaceId,
            Enum.Parse<ProjectStatus>(reader.GetString(reader.GetOrdinal("status")), ignoreCase: false),
            DateTimeOffset.Parse(reader.GetString(reader.GetOrdinal("created_at_utc")), System.Globalization.CultureInfo.InvariantCulture),
            DateTimeOffset.Parse(reader.GetString(reader.GetOrdinal("updated_at_utc")), System.Globalization.CultureInfo.InvariantCulture));
    }

    private static string NormalizeName(string name) => name.Normalize(System.Text.NormalizationForm.FormKC).ToUpperInvariant();
}
