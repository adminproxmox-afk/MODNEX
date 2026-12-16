using Modnex.Launcher.Core.Contracts;
using Modnex.Launcher.Core.Projects;
using Modnex.Launcher.ViewModels;
using Xunit;

namespace Modnex.Launcher.Tests;

public sealed class MainViewModelTests
{
    [Fact]
    public async Task ProjectPageLoadsAndCreatesAndUpdatesSavedDrafts()
    {
        var existing = new ModProject(Guid.NewGuid(), "First", IncompleteTarget(), "initial", null,
            ProjectStatus.Draft, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow);
        var manager = new TestProjectManager([existing]);
        var configuration = LauncherConfiguration.CreateDefault(Path.Combine(Path.GetTempPath(), "MODARA-vm-tests"));
        var viewModel = new MainViewModel(configuration, manager);
        var page = viewModel.ProjectsPage;

        await page.InitialLoad;
        Assert.Single(page.Projects);
        Assert.Equal(existing.Name, page.Projects[0]);
        Assert.Equal(1, page.ProjectCount);

        page.EditProjectCommand.Execute(existing.Name);
        page.ProjectName = "Renamed";
        page.ProjectDescription = "Updated from the editor";
        await page.SaveProjectCommand.ExecuteAsync(null);
        Assert.Equal("Renamed", page.Projects[0]);
        Assert.Equal("Project changes saved.", page.ProjectStatusMessage);

        page.ProjectName = "Second";
        await page.SaveProjectCommand.ExecuteAsync(null);
        Assert.Equal(2, page.ProjectCount);
        Assert.Equal("Second", page.Projects[1]);
        Assert.Contains("saved locally", page.ProjectStatusMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task EmptyAndStorageErrorStatesAreVisible()
    {
        var manager = new TestProjectManager([]);
        var configuration = LauncherConfiguration.CreateDefault(Path.Combine(Path.GetTempPath(), "MODARA-vm-tests"));
        var page = new MainViewModel(configuration, manager).ProjectsPage;

        await page.InitialLoad;
        Assert.Empty(page.Projects);
        Assert.True(page.HasNoProjects);
        Assert.Contains("No projects", page.ProjectStatusMessage, StringComparison.OrdinalIgnoreCase);

        manager.FailReads = true;
        await page.RefreshProjectsCommand.ExecuteAsync(null);
        Assert.True(page.IsProjectLoadFailed);
        Assert.False(page.HasNoProjects);
        Assert.Contains("could not be read", page.ProjectStatusMessage, StringComparison.OrdinalIgnoreCase);
    }

    private static GameTarget IncompleteTarget() =>
        new("minecraft", null, null, new LoaderSelection(LoaderState.Unspecified));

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
