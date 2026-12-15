using Microsoft.Data.Sqlite;
using Modnex.Launcher.Core.Contracts;
using System.Reflection;

namespace Modnex.Launcher.Infrastructure.Data;

public sealed record SqliteMigration(int Version, string ResourceName);

public sealed class LauncherDatabaseException(string message, Exception? innerException = null) : Exception(message, innerException);

/// <summary>Opens the local database and applies immutable embedded SQL migrations.</summary>
public sealed class SqliteDatabase
{
    internal static readonly IReadOnlyList<SqliteMigration> Migrations =
    [
        new(1, "Modnex.Launcher.Infrastructure.Data.Migrations.001_CreateProjects.sql"),
        new(2, "Modnex.Launcher.Infrastructure.Data.Migrations.002_ProjectLookupIndexes.sql"),
    ];

    private readonly string _databasePath;
    private readonly string _backupDirectory;
    private readonly IAppLogger _logger;
    private readonly IReadOnlyList<SqliteMigration> _migrations;

    public SqliteDatabase(string databasePath, IAppLogger logger)
        : this(databasePath, logger, Migrations)
    {
    }

    internal SqliteDatabase(string databasePath, IAppLogger logger, IReadOnlyList<SqliteMigration> migrations)
    {
        _databasePath = Path.GetFullPath(databasePath);
        _backupDirectory = Path.Combine(Path.GetDirectoryName(_databasePath)!, "backups");
        _logger = logger;
        _migrations = migrations.OrderBy(migration => migration.Version).ToArray();
        ValidateMigrations(_migrations);
    }

    public string DatabasePath => _databasePath;

    public void Initialize(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Directory.CreateDirectory(Path.GetDirectoryName(_databasePath)!);

        using var connection = OpenConnection(_databasePath);
        var currentVersion = ReadUserVersion(connection);
        var targetVersion = _migrations.Count == 0 ? 0 : _migrations[^1].Version;
        if (currentVersion > targetVersion)
            throw new InvalidOperationException("The local database was created by a newer version of MODARA.");

        while (currentVersion < targetVersion)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var migration = _migrations.SingleOrDefault(item => item.Version == currentVersion + 1)
                ?? throw new InvalidOperationException("A required database migration is unavailable.");

            string? backupPath = null;
            try
            {
                if (currentVersion > 0)
                    backupPath = CreateVerifiedBackup(connection, currentVersion, migration.Version);
                ApplyMigration(connection, migration, cancellationToken);
                currentVersion = migration.Version;
                _logger.Info("Database migration applied.", new Dictionary<string, object?>
                {
                    ["schemaVersion"] = currentVersion
                });
                if (backupPath is not null)
                {
                    try
                    {
                        PruneBackups();
                    }
                    catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                    {
                        _logger.Warning("Old database migration backups could not be pruned.");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.Error("Database migration failed.", exception, new Dictionary<string, object?>
                {
                    ["fromSchemaVersion"] = currentVersion,
                    ["toSchemaVersion"] = migration.Version
                });
                var recoveryMessage = backupPath is null
                    ? "MODARA could not update its local database. The migration was not applied and no verified backup was created. Check free disk space and access to the local application data folder, then restart."
                    : $"MODARA could not update its local database. The failed migration was rolled back. Close MODARA and restore the verified backup at '{backupPath}' over modara.db, then restart.";
                throw new LauncherDatabaseException(recoveryMessage, exception);
            }
        }
    }

    public SqliteConnection OpenConnection()
    {
        var connection = OpenConnection(_databasePath);
        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public static string GetDefaultDatabasePath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(appData))
            appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        if (string.IsNullOrWhiteSpace(appData))
            throw new InvalidOperationException("A local application data folder could not be determined.");

        return Path.Combine(appData, "MODARA", "modara.db");
    }

    private string CreateVerifiedBackup(SqliteConnection source, int fromVersion, int toVersion)
    {
        Directory.CreateDirectory(_backupDirectory);
        var timestamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd'T'HHmmssfff'Z'");
        var fileName = $"migration-from-{fromVersion}-to-{toVersion}-{timestamp}-{Guid.NewGuid():N}.db";
        var finalPath = Path.Combine(_backupDirectory, fileName);
        var temporaryPath = finalPath + ".tmp";

        try
        {
            using (var destination = OpenConnection(temporaryPath, pooling: false))
                source.BackupDatabase(destination);

            VerifyIntegrity(temporaryPath);
            File.Move(temporaryPath, finalPath);
            _logger.Info("Database migration backup created.", new Dictionary<string, object?>
            {
                ["fromSchemaVersion"] = fromVersion,
                ["toSchemaVersion"] = toVersion
            });
            return finalPath;
        }
        catch
        {
            try
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
            catch (Exception cleanupException) when (cleanupException is IOException or UnauthorizedAccessException)
            {
                _logger.Warning("Temporary database backup could not be removed.");
            }
            throw;
        }
    }

    private void PruneBackups()
    {
        var backups = Directory.EnumerateFiles(_backupDirectory, "migration-*.db")
            .Select(path => new FileInfo(path))
            .OrderByDescending(file => file.CreationTimeUtc)
            .ToArray();

        foreach (var oldBackup in backups.Skip(3))
            oldBackup.Delete();
    }

    private static void VerifyIntegrity(string path)
    {
        using var connection = OpenConnection(path, pooling: false);
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA integrity_check;";
        if (!string.Equals(command.ExecuteScalar() as string, "ok", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The SQLite backup failed its integrity check.");
    }

    private static void ApplyMigration(SqliteConnection connection, SqliteMigration migration, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(migration.ResourceName)
            ?? throw new InvalidOperationException("A required database migration resource is missing.");
        using var reader = new StreamReader(stream);
        var sql = reader.ReadToEnd();

        using var transaction = connection.BeginTransaction();
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        using (var versionCommand = connection.CreateCommand())
        {
            versionCommand.Transaction = transaction;
            versionCommand.CommandText = $"PRAGMA user_version = {migration.Version};";
            versionCommand.ExecuteNonQuery();
        }

        cancellationToken.ThrowIfCancellationRequested();
        transaction.Commit();
    }

    private static int ReadUserVersion(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version;";
        return Convert.ToInt32(command.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture);
    }

    private static SqliteConnection OpenConnection(string path, bool pooling = false)
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true,
            DefaultTimeout = 5,
            Pooling = pooling
        }.ToString());
        connection.Open();
        return connection;
    }

    private static void ValidateMigrations(IReadOnlyList<SqliteMigration> migrations)
    {
        for (var index = 0; index < migrations.Count; index++)
        {
            if (migrations[index].Version != index + 1 || string.IsNullOrWhiteSpace(migrations[index].ResourceName))
                throw new ArgumentException("Migrations must have contiguous positive integer versions and resource names.", nameof(migrations));
        }
    }
}
