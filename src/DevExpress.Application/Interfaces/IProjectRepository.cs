using DevExpress.Domain.Entities;

namespace DevExpress.Application.Interfaces;

public interface IProjectRepository
{
    Task<IReadOnlyList<Project>> GetProjectsAsync(CancellationToken cancellationToken);
    Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Project> CreateAsync(Project project, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Project project, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
