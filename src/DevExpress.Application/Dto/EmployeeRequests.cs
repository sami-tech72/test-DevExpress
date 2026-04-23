namespace DevExpress.Application.Dto;

public sealed record SaveEmployeeRequest(
    string Name,
    string Dob,
    string Address);

public sealed record SaveTaskRequest(
    string Name,
    string Description,
    string DueDate);

public sealed record SaveTaskByEmployeeRequest(
    int EmployeeId,
    IReadOnlyList<SaveTaskRequest> Tasks);
