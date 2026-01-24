namespace DevExpress.Application.Dto;

public sealed record WorkItemDto(
    Guid Id,
    Guid ProjectId,
    string ProjectName,
    string Title,
    string Type,
    string Status,
    string Assignee,
    string DueDate,
    int Priority,
    decimal EstimateHours);
