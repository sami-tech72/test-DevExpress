namespace DevExpress.Domain.Entities;

public sealed class Employee
{
    public Employee(int employeeId, string name, DateTime dob, string address)
    {
        EmployeeId = employeeId;
        Name = name;
        Dob = dob;
        Address = address;
    }

    public int EmployeeId { get; }
    public string Name { get; }
    public DateTime Dob { get; }
    public string Address { get; }
}
