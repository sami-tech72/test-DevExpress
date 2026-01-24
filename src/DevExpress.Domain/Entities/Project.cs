using DevExpress.Domain.Enums;

namespace DevExpress.Domain.Entities;

public sealed class Project
{
    public Project(
        Guid id,
        string name,
        Guid customerId,
        ProjectStatus status,
        DateOnly startDate,
        DateOnly targetDate,
        decimal budget,
        decimal spent,
        int progress,
        string executiveSponsor)
    {
        Id = id;
        Name = name;
        CustomerId = customerId;
        Status = status;
        StartDate = startDate;
        TargetDate = targetDate;
        Budget = budget;
        Spent = spent;
        Progress = progress;
        ExecutiveSponsor = executiveSponsor;
    }

    public Guid Id { get; }
    public string Name { get; }
    public Guid CustomerId { get; }
    public ProjectStatus Status { get; }
    public DateOnly StartDate { get; }
    public DateOnly TargetDate { get; }
    public decimal Budget { get; }
    public decimal Spent { get; }
    public int Progress { get; }
    public string ExecutiveSponsor { get; }
}
