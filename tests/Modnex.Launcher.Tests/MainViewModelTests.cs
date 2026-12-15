using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.Core.Projects;
using Modnex.Launcher.ViewModels;
using Xunit;

namespace Modnex.Launcher.Tests;

public sealed class MainViewModelTests
{
    [Fact]
    public async Task SavedProjectsLoadAndCreateAndUpdateCommandsUseProjectManager()
    {
        var existing = new ModProject(Guid.NewGuid(), "First", new GameTarget("minecraft", null, null,
            new LoaderSelection(LoaderState.Unspecified)), "initial", null, ProjectStatus.Draft,
            DateTimeOffset.UtcNow, DateTimeOffset.UtcNow);
        var manager = new TestProjectManager([existing]);
        var configuration = LauncherConfiguration.CreateDefault(Path.Combine(Path.GetTempPath(), "MODARA-vm-tests"));
        var viewModel = new MainViewModel(configuration, manager);

        await viewModel.RefreshProjectsCommand.ExecuteAsync(null);
        Assert.Single(viewModel.Projects);
        Assert.Equal(existing.Name, viewModel.Projects[0].Name);
        Assert.Equal(1, viewModel.ProjectCount);

        viewModel.SelectedProject = existing;
        viewModel.ProjectName = "Renamed";
        viewModel.ProjectDescription = "Updated from the editor";
        await viewModel.UpdateProjectCommand.ExecuteAsync(null);
        Assert.Equal("Renamed", viewModel.Projects[0].Name);
        Assert.Equal("Updated from the editor", viewModel.Projects[0].Description);

        viewModel.NewProjectCommand.Execute(null);
        viewModel.ProjectName = "Second";
        await viewModel.CreateProjectCommand.ExecuteAsync(null);
        Assert.Equal(2, viewModel.ProjectCount);
        Assert.Equal("Second", viewModel.Projects[0].Name);
        Assert.Contains("saved", viewModel.ProjectStatusMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task EmptyAndStorageErrorStatesAreVisible()
    {
        var manager = new TestProjectManager([]);
        var configuration = LauncherConfiguration.CreateDefault(Path.Combine(Path.GetTempPath(), "MODARA-vm-tests"));
        var viewModel = new MainViewModel(configuration, manager);

        await viewModel.RefreshProjectsCommand.ExecuteAsync(null);
        Assert.Empty(viewModel.Projects);
        Assert.True(viewModel.HasNoProjects);
        Assert.Contains("No projects", viewModel.ProjectStatusMessage, StringComparison.OrdinalIgnoreCase);

        manager.FailReads = true;
        await viewModel.RefreshProjectsCommand.ExecuteAsync(null);
        Assert.True(viewModel.IsProjectLoadFailed);
        Assert.False(viewModel.HasNoProjects);
        Assert.Contains("could not be read", viewModel.ProjectStatusMessage, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class TestProjectManager(IEnumerable<ModProject> projects) : IProjectManager
    {
        private readonly List<ModProject> _projects = projects.ToList();
        public bool FailReads { get; set; }

        public Task<ModProject> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken)
        {
            var now = DateTimeOffset.UtcNow;
            var project = new ModProject(Guid.NewGuid(), request.Name.Trim(), request.Target, request.Description.Trim(),
                request.WorkspaceId, ProjectStatus.Draft, now, now);
            _projects.Insert(0, project);
            return Task.FromResult(project);
        }

        public Task<ModProject?> GetAsync(Guid projectId, CancellationToken cancellationToken)
        {
            ThrowWhenReadsFail();
            return Task.FromResult(_projects.FirstOrDefault(project => project.Id == projectId));
        }

        public Task<IReadOnlyList<ModProject>> ListAsync(CancellationToken cancellationToken)
        {
            ThrowWhenReadsFail();
            return Task.FromResult<IReadOnlyList<ModProject>>(_projects.ToArray());
        }

        public Task<ModProject> UpdateMetadataAsync(Guid projectId, UpdateProjectMetadataRequest request, CancellationToken cancellationToken)
        {
            var index = _projects.FindIndex(project => project.Id == projectId);
            var updated = _projects[index] with
            {
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                Target = request.Target,
                WorkspaceId = request.WorkspaceId,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            _projects[index] = updated;
            return Task.FromResult(updated);
        }

        public Task<ModProject> TransitionStatusAsync(Guid projectId, ProjectStatus nextStatus, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        private void ThrowWhenReadsFail()
        {
            if (FailReads)
                throw new ProjectManagerException("The project could not be read from or saved to local storage.");
        }
    }
}
