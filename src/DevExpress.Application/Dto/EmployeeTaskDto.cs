namespace DevExpress.Application.Dto;

public sealed record EmployeeTaskDto(
    int TaskId,
    int EmployeeId,
    string Name,
    string Description,
    string DueDate);
