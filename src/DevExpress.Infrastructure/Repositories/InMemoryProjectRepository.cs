using DevExpress.Application.Interfaces;
using DevExpress.Domain.Entities;
using DevExpress.Infrastructure.Data;

namespace DevExpress.Infrastructure.Repositories;

public sealed class InMemoryProjectRepository(InMemoryDataStore dataStore) : IProjectRepository
{
    private readonly InMemoryDataStore _dataStore = dataStore;

    public Task<IReadOnlyList<Project>> GetProjectsAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.Projects);
    }

    public Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var project = _dataStore.Projects.FirstOrDefault(item => item.Id == id);
        return Task.FromResult(project);
    }

    public Task<Project> CreateAsync(Project project, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.AddProject(project));
    }

    public Task<bool> UpdateAsync(Project project, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.UpdateProject(project));
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.DeleteProject(id));
    }
}
