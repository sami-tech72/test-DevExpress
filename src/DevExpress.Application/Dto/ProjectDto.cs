namespace DevExpress.Application.Dto;

public sealed record ProjectDto(
    Guid Id,
    string Name,
    Guid CustomerId,
    string CustomerName,
    string Status,
    string StartDate,
    string TargetDate,
    decimal Budget,
    decimal Spent,
    int Progress,
    string ExecutiveSponsor);
