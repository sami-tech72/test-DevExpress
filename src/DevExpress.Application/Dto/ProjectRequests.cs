namespace DevExpress.Application.Dto;

public sealed record CreateProjectRequest(
    string Name,
    Guid CustomerId,
    string Status,
    string StartDate,
    string TargetDate,
    decimal Budget,
    decimal Spent,
    int Progress,
    string ExecutiveSponsor);

public sealed record UpdateProjectRequest(
    string Name,
    Guid CustomerId,
    string Status,
    string StartDate,
    string TargetDate,
    decimal Budget,
    decimal Spent,
    int Progress,
    string ExecutiveSponsor);
