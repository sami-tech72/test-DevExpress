using DevExpress.Domain.Enums;

namespace DevExpress.Domain.Entities;

public sealed class WorkItem
{
    public WorkItem(
        Guid id,
        Guid projectId,
        string title,
        WorkItemType type,
        WorkItemStatus status,
        string assignee,
        DateOnly dueDate,
        int priority,
        decimal estimateHours)
    {
        Id = id;
        ProjectId = projectId;
        Title = title;
        Type = type;
        Status = status;
        Assignee = assignee;
        DueDate = dueDate;
        Priority = priority;
        EstimateHours = estimateHours;
    }

    public Guid Id { get; }
    public Guid ProjectId { get; }
    public string Title { get; }
    public WorkItemType Type { get; }
    public WorkItemStatus Status { get; }
    public string Assignee { get; }
    public DateOnly DueDate { get; }
    public int Priority { get; }
    public decimal EstimateHours { get; }
}
