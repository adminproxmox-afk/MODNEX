using Modnex.Launcher.Core.Contracts;
using System.Text.Json;

namespace Modnex.Launcher.Core.Projects;

public class ProjectManagerException(string message, Exception? innerException = null) : Exception(message, innerException);
public sealed class DuplicateProjectNameException() : ProjectManagerException("A project with this name already exists.");
public sealed class ProjectNotFoundException() : ProjectManagerException("The requested project was not found.");
public sealed class ProjectValidationException(IReadOnlyList<string> errors)
    : ProjectManagerException($"Project details are invalid: {string.Join(", ", errors)}.")
{
    public IReadOnlyList<string> Errors { get; } = errors;
}

public sealed class ProjectManager(IProjectRepository repository, IWorkspaceManager? workspaceManager = null, TimeProvider? timeProvider = null) : IProjectManager
{
    private static readonly IReadOnlyDictionary<ProjectStatus, ProjectStatus[]> AllowedTransitions =
        new Dictionary<ProjectStatus, ProjectStatus[]>
        {
            [ProjectStatus.Draft] = [ProjectStatus.Planning, ProjectStatus.Archived],
            [ProjectStatus.Planning] = [ProjectStatus.InProgress, ProjectStatus.Archived],
            [ProjectStatus.InProgress] = [ProjectStatus.BuildFailed, ProjectStatus.ReadyForReview, ProjectStatus.Archived],
            [ProjectStatus.BuildFailed] = [ProjectStatus.InProgress, ProjectStatus.Archived],
            [ProjectStatus.ReadyForReview] = [ProjectStatus.InProgress, ProjectStatus.Installed, ProjectStatus.Archived],
            [ProjectStatus.Installed] = [ProjectStatus.InProgress, ProjectStatus.Archived],
            [ProjectStatus.Archived] = []
        };

    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    public async Task<ModProject> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var (name, target, description) = ValidateMetadata(request.Name, request.Target, request.Description);
        await ValidateWorkspaceAsync(request.WorkspaceId, cancellationToken).ConfigureAwait(false);
        var now = _timeProvider.GetUtcNow();
        var project = new ModProject(Guid.NewGuid(), name, target, description, request.WorkspaceId, ProjectStatus.Draft, now, now);
        return await StorageAsync(() => repository.CreateAsync(project, cancellationToken)).ConfigureAwait(false);
    }

    public Task<ModProject?> GetAsync(Guid projectId, CancellationToken cancellationToken)
    {
        if (projectId == Guid.Empty)
            throw new ProjectValidationException(["project_id_required"]);
        return StorageAsync(() => repository.GetAsync(projectId, cancellationToken));
    }

    public Task<IReadOnlyList<ModProject>> ListAsync(CancellationToken cancellationToken) =>
        StorageAsync(() => repository.ListAsync(cancellationToken));

    public async Task<ModProject> UpdateMetadataAsync(Guid projectId, UpdateProjectMetadataRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (projectId == Guid.Empty)
            throw new ProjectValidationException(["project_id_required"]);
        var (name, target, description) = ValidateMetadata(request.Name, request.Target, request.Description);
        await ValidateWorkspaceAsync(request.WorkspaceId, cancellationToken).ConfigureAwait(false);

        var current = await StorageAsync(() => repository.GetAsync(projectId, cancellationToken)).ConfigureAwait(false)
            ?? throw new ProjectNotFoundException();
        if (current.Status == ProjectStatus.Archived)
            throw new ProjectManagerException("Archived projects cannot be changed.");
        if (current.Status != ProjectStatus.Draft && !IsExecutableTarget(target))
            throw new ProjectManagerException("Projects beyond Draft must keep a complete game target and loader selection.");
        if ((current.Status is ProjectStatus.InProgress or ProjectStatus.BuildFailed or ProjectStatus.ReadyForReview or ProjectStatus.Installed)
            && request.WorkspaceId != current.WorkspaceId)
            throw new ProjectManagerException("The workspace cannot be changed after project execution has started.");

        var updated = current with
        {
            Name = name,
            Target = target,
            Description = description,
            WorkspaceId = request.WorkspaceId,
            UpdatedAt = _timeProvider.GetUtcNow()
        };
        return await StorageAsync(async () => await repository.UpdateMetadataAsync(updated, current.Status, current.UpdatedAt, cancellationToken)
            .ConfigureAwait(false) ?? await ThrowProjectChangedAsync(projectId, cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
    }

    public async Task<ModProject> TransitionStatusAsync(Guid projectId, ProjectStatus nextStatus, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (projectId == Guid.Empty || !Enum.IsDefined(nextStatus))
            throw new ProjectValidationException(["project_or_status_invalid"]);

        var current = await StorageAsync(() => repository.GetAsync(projectId, cancellationToken)).ConfigureAwait(false)
            ?? throw new ProjectNotFoundException();
        if (!AllowedTransitions[current.Status].Contains(nextStatus))
            throw new ProjectManagerException("This project status transition is not allowed.");
        if ((nextStatus is ProjectStatus.Planning or ProjectStatus.InProgress or ProjectStatus.ReadyForReview or ProjectStatus.Installed)
            && !IsExecutableTarget(current.Target))
            throw new ProjectManagerException("Complete the game target and loader selection before advancing this project.");
        if (nextStatus is ProjectStatus.InProgress or ProjectStatus.ReadyForReview or ProjectStatus.Installed)
        {
            if (!current.WorkspaceId.HasValue)
                throw new ProjectManagerException("Bind an available workspace before starting project execution.");
            await ValidateWorkspaceAsync(current.WorkspaceId, cancellationToken).ConfigureAwait(false);
        }

        return await StorageAsync(async () => await repository.UpdateStatusAsync(projectId, current.Status, current.UpdatedAt,
            nextStatus, _timeProvider.GetUtcNow(), cancellationToken).ConfigureAwait(false)
            ?? await ThrowProjectChangedAsync(projectId, cancellationToken).ConfigureAwait(false)).ConfigureAwait(false);
    }

    private async Task<ModProject> ThrowProjectChangedAsync(Guid projectId, CancellationToken cancellationToken)
    {
        if (await StorageAsync(() => repository.GetAsync(projectId, cancellationToken)).ConfigureAwait(false) is null)
            throw new ProjectNotFoundException();
        throw new ProjectManagerException("The project changed while this action was being saved. Reload it and try again.");
    }

    private async Task ValidateWorkspaceAsync(Guid? workspaceId, CancellationToken cancellationToken)
    {
        if (!workspaceId.HasValue)
            return;
        if (workspaceManager is null)
            throw new ProjectManagerException("Workspace bindings are not available yet; save this project without a workspace.");
        var binding = await workspaceManager.GetBindingAsync(workspaceId.Value, cancellationToken).ConfigureAwait(false);
        if (binding is null || binding.Availability != WorkspaceAvailability.Available)
            throw new ProjectManagerException("The selected workspace is unavailable.");
    }

    private static (string Name, GameTarget Target, string Description) ValidateMetadata(string? rawName, GameTarget? target, string? rawDescription)
    {
        var errors = new List<string>();
        var name = rawName?.Trim() ?? string.Empty;
        var description = rawDescription?.Trim() ?? string.Empty;
        if (name.Length is < 1 or > 120)
            errors.Add("name_length_invalid");
        else
        {
            try { _ = name.Normalize(System.Text.NormalizationForm.FormKC); }
            catch (ArgumentException) { errors.Add("name_unicode_invalid"); }
        }
        if (description.Length > 4000)
            errors.Add("description_too_long");
        if (target is null)
            errors.Add("game_target_required");
        else
        {
            if (!IsValidKey(target.GameKey, 100))
                errors.Add("game_key_invalid");
            if (target.Loader is null)
                errors.Add("loader_required");
            else
            {
                if (!Enum.IsDefined(target.Loader.State))
                    errors.Add("loader_state_invalid");
                if (target.Loader.State == LoaderState.Selected && string.IsNullOrWhiteSpace(target.Loader.Key))
                    errors.Add("loader_key_required");
                if (target.Loader.State != LoaderState.Selected && (target.Loader.Key is not null || target.Loader.Version is not null))
                    errors.Add("loader_details_conflict_with_state");
            }
            if (target.Edition?.Length > 80 || target.GameVersion?.Length > 80 || target.Loader?.Key?.Length > 100 || target.Loader?.Version?.Length > 80)
                errors.Add("target_value_too_long");
        }

        if (errors.Count > 0)
            throw new ProjectValidationException(errors);
        return (name, target!, description);
    }

    private static bool IsExecutableTarget(GameTarget target) =>
        !string.IsNullOrWhiteSpace(target.GameKey)
        && !string.IsNullOrWhiteSpace(target.Edition)
        && !string.IsNullOrWhiteSpace(target.GameVersion)
        && target.Loader is not null
        && target.Loader.State != LoaderState.Unspecified
        && (target.Loader.State == LoaderState.NotApplicable
            || target.Loader.State == LoaderState.Selected && !string.IsNullOrWhiteSpace(target.Loader.Key));

    private static bool IsValidKey(string? value, int maxLength) =>
        !string.IsNullOrWhiteSpace(value)
        && value.Length <= maxLength
        && char.IsAsciiLetterOrDigit(value[0])
        && value.All(character => char.IsAsciiLetterOrDigit(character) || character is '-' or '_' or '.');

    private static async Task<T> StorageAsync<T>(Func<Task<T>> operation)
    {
        try
        {
            return await operation().ConfigureAwait(false);
        }
        catch (Microsoft.Data.Sqlite.SqliteException exception) when (exception.SqliteExtendedErrorCode == 2067)
        {
            throw new DuplicateProjectNameException();
        }
        catch (Exception exception) when (exception is Microsoft.Data.Sqlite.SqliteException
            or JsonException or InvalidDataException or FormatException or ArgumentException)
        {
            throw new ProjectManagerException("The project could not be read from or saved to local storage.", exception);
        }
    }
}
