namespace DevExpress.Domain.Entities;

public sealed class EmployeeTask
{
    public EmployeeTask(int taskId, int employeeId, string name, string description, DateTime dueDate)
    {
        TaskId = taskId;
        EmployeeId = employeeId;
        Name = name;
        Description = description;
        DueDate = dueDate;
    }

    public int TaskId { get; }
    public int EmployeeId { get; }
    public string Name { get; }
    public string Description { get; }
    public DateTime DueDate { get; }
}
