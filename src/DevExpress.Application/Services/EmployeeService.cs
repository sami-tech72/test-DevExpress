using DevExpress.Application.Dto;
using DevExpress.Application.Interfaces;
using DevExpress.Domain.Entities;
using System.Globalization;

namespace DevExpress.Application.Services;

public sealed class EmployeeService(IEmployeeRepository employeeRepository)
{
    private readonly IEmployeeRepository _employeeRepository = employeeRepository;
    private const string DateFormat = "yyyy-MM-dd";
    private static readonly DateTime EmployeeDobLimit = new(2000, 1, 1);
    private static readonly DateTime TaskDueDateMinimum = new(2021, 10, 1);

    // Required business-layer method: SaveEmployee (CREATE).
    public Task<ServiceResult<EmployeeDto>> SaveEmployee(
        SaveEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        return SaveEmployeeAsync(request, cancellationToken);
    }

    public async Task<ServiceResult<EmployeeDto>> SaveEmployeeAsync(
        SaveEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateEmployeeRequest(request);
        if (validationError is not null)
        {
            return ServiceResult<EmployeeDto>.ValidationFailed(validationError);
        }

        if (!TryParseDate(request.Dob, out var dob))
        {
            return ServiceResult<EmployeeDto>.ValidationFailed("DOB must be a valid date in yyyy-MM-dd format.");
        }

        if (dob >= EmployeeDobLimit)
        {
            return ServiceResult<EmployeeDto>.ValidationFailed("DOB must be before 2000-01-01.");
        }

        var employee = new Employee(0, request.Name.Trim(), dob, request.Address.Trim());
        var savedEmployee = await _employeeRepository.SaveEmployeeAsync(employee, cancellationToken);
        return ServiceResult<EmployeeDto>.Success(MapEmployee(savedEmployee));
    }

    // Required business-layer method: GetEmployees (READ).
    public Task<IReadOnlyList<EmployeeDto>> GetEmployees(CancellationToken cancellationToken)
    {
        return GetEmployeesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EmployeeDto>> GetEmployeesAsync(CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetEmployeesAsync(cancellationToken);
        return employees
            .OrderBy(employee => employee.Name)
            .Select(MapEmployee)
            .ToList();
    }

    public async Task<EmployeeDto?> GetEmployeeAsync(int employeeId, CancellationToken cancellationToken)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken);
        return employee is null ? null : MapEmployee(employee);
    }

    // Required business-layer method: SaveTaskByEmployee (CREATE).
    public Task<ServiceResult<IReadOnlyList<EmployeeTaskDto>>> SaveTaskByEmployee(
        SaveTaskByEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        return SaveTaskByEmployeeAsync(request, cancellationToken);
    }

    public async Task<ServiceResult<IReadOnlyList<EmployeeTaskDto>>> SaveTaskByEmployeeAsync(
        SaveTaskByEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        if (request.EmployeeId <= 0)
        {
            return ServiceResult<IReadOnlyList<EmployeeTaskDto>>.ValidationFailed("EmployeeId must be greater than zero.");
        }

        if (request.Tasks is null || request.Tasks.Count == 0)
        {
            return ServiceResult<IReadOnlyList<EmployeeTaskDto>>.ValidationFailed("At least one task is required.");
        }

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            return ServiceResult<IReadOnlyList<EmployeeTaskDto>>.NotFound("Employee not found.");
        }

        var taskEntities = new List<EmployeeTask>(request.Tasks.Count);
        for (var index = 0; index < request.Tasks.Count; index++)
        {
            var task = request.Tasks[index];
            var taskValidationError = ValidateTaskRequest(task, index + 1);
            if (taskValidationError is not null)
            {
                return ServiceResult<IReadOnlyList<EmployeeTaskDto>>.ValidationFailed(taskValidationError);
            }

            if (!TryParseDate(task.DueDate, out var dueDate))
            {
                return ServiceResult<IReadOnlyList<EmployeeTaskDto>>.ValidationFailed(
                    $"Task {index + 1}: DueDate must be a valid date in yyyy-MM-dd format.");
            }

            if (dueDate <= TaskDueDateMinimum)
            {
                return ServiceResult<IReadOnlyList<EmployeeTaskDto>>.ValidationFailed(
                    $"Task {index + 1}: DueDate must be after 2021-10-01.");
            }

            taskEntities.Add(new EmployeeTask(
                0,
                request.EmployeeId,
                task.Name.Trim(),
                task.Description?.Trim() ?? string.Empty,
                dueDate));
        }

        var savedTasks = await _employeeRepository.SaveTasksByEmployeeAsync(
            request.EmployeeId,
            taskEntities,
            cancellationToken);

        var result = savedTasks
            .OrderBy(task => task.DueDate)
            .Select(MapEmployeeTask)
            .ToList();

        return ServiceResult<IReadOnlyList<EmployeeTaskDto>>.Success(result);
    }

    private static EmployeeDto MapEmployee(Employee employee)
    {
        return new EmployeeDto(
            employee.EmployeeId,
            employee.Name,
            employee.Dob.ToString(DateFormat, CultureInfo.InvariantCulture),
            employee.Address);
    }

    private static EmployeeTaskDto MapEmployeeTask(EmployeeTask task)
    {
        return new EmployeeTaskDto(
            task.TaskId,
            task.EmployeeId,
            task.Name,
            task.Description,
            task.DueDate.ToString(DateFormat, CultureInfo.InvariantCulture));
    }

    private static string? ValidateEmployeeRequest(SaveEmployeeRequest request)
    {
        if (request is null)
        {
            return "Employee request is required.";
        }

        var name = request.Name?.Trim() ?? string.Empty;
        if (name.Length is < 3 or > 30)
        {
            return "Employee name length must be between 3 and 30 characters.";
        }

        var address = request.Address?.Trim() ?? string.Empty;
        if (address.Length > 150)
        {
            return "Address length must be 150 characters or fewer.";
        }

        if (string.IsNullOrWhiteSpace(request.Dob))
        {
            return "DOB is required.";
        }

        return null;
    }

    private static string? ValidateTaskRequest(SaveTaskRequest task, int index)
    {
        if (task is null)
        {
            return $"Task {index} is required.";
        }

        var name = task.Name?.Trim() ?? string.Empty;
        if (name.Length is < 3 or > 50)
        {
            return $"Task {index}: Name length must be between 3 and 50 characters.";
        }

        var description = task.Description?.Trim() ?? string.Empty;
        if (description.Length > 150)
        {
            return $"Task {index}: Description length must be 150 characters or fewer.";
        }

        if (string.IsNullOrWhiteSpace(task.DueDate))
        {
            return $"Task {index}: DueDate is required.";
        }

        return null;
    }

    private static bool TryParseDate(string value, out DateTime parsedDate)
    {
        return DateTime.TryParseExact(
            value,
            DateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out parsedDate);
    }
}
