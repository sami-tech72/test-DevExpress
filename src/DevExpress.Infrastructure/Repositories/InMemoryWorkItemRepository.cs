using DevExpress.Application.Interfaces;
using DevExpress.Domain.Entities;
using DevExpress.Infrastructure.Data;

namespace DevExpress.Infrastructure.Repositories;

public sealed class InMemoryWorkItemRepository(InMemoryDataStore dataStore) : IWorkItemRepository
{
    private readonly InMemoryDataStore _dataStore = dataStore;

    public Task<IReadOnlyList<WorkItem>> GetWorkItemsAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.WorkItems);
    }

    public Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var workItem = _dataStore.WorkItems.FirstOrDefault(item => item.Id == id);
        return Task.FromResult(workItem);
    }

    public Task<WorkItem> CreateAsync(WorkItem workItem, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.AddWorkItem(workItem));
    }

    public Task<bool> UpdateAsync(WorkItem workItem, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.UpdateWorkItem(workItem));
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.DeleteWorkItem(id));
    }
}
