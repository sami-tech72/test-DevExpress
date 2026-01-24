using DevExpress.Domain.Entities;

namespace DevExpress.Application.Interfaces;

public interface IWorkItemRepository
{
    Task<IReadOnlyList<WorkItem>> GetWorkItemsAsync(CancellationToken cancellationToken);
    Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<WorkItem> CreateAsync(WorkItem workItem, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(WorkItem workItem, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
