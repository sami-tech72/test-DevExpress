namespace DevExpress.Application.Dto;

public sealed record CreateWorkItemRequest(
    Guid ProjectId,
    string Title,
    string Type,
    string Status,
    string Assignee,
    string DueDate,
    int Priority,
    decimal EstimateHours);

public sealed record UpdateWorkItemRequest(
    Guid ProjectId,
    string Title,
    string Type,
    string Status,
    string Assignee,
    string DueDate,
    int Priority,
    decimal EstimateHours);
