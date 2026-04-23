using DevExpress.Domain.Entities;

namespace DevExpress.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee> SaveEmployeeAsync(Employee employee, CancellationToken cancellationToken);
    Task<IReadOnlyList<Employee>> GetEmployeesAsync(CancellationToken cancellationToken);
    Task<Employee?> GetByIdAsync(int employeeId, CancellationToken cancellationToken);
    Task<IReadOnlyList<EmployeeTask>> SaveTasksByEmployeeAsync(
        int employeeId,
        IReadOnlyList<EmployeeTask> tasks,
        CancellationToken cancellationToken);
}
