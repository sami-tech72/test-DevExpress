using DevExpress.Application.Interfaces;
using DevExpress.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DevExpress.Infrastructure.Repositories;

public sealed class SqlEmployeeRepository(IConfiguration configuration) : IEmployeeRepository
{
    private readonly IConfiguration _configuration = configuration;

    public async Task<Employee> SaveEmployeeAsync(Employee employee, CancellationToken cancellationToken)
    {
        const string sql = """
                           INSERT INTO Employee (Name, DOB, Address)
                           OUTPUT INSERTED.EmployeeId, INSERTED.Name, INSERTED.DOB, INSERTED.Address
                           VALUES (@Name, @Dob, @Address);
                           """;

        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Name", employee.Name);
        command.Parameters.AddWithValue("@Dob", employee.Dob);
        command.Parameters.AddWithValue("@Address", employee.Address);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Failed to save employee.");
        }

        return new Employee(
            reader.GetInt32(reader.GetOrdinal("EmployeeId")),
            reader.GetString(reader.GetOrdinal("Name")),
            reader.GetDateTime(reader.GetOrdinal("DOB")),
            reader.GetString(reader.GetOrdinal("Address")));
    }

    public async Task<IReadOnlyList<Employee>> GetEmployeesAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT EmployeeId, Name, DOB, Address
                           FROM Employee
                           ORDER BY Name;
                           """;

        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var employees = new List<Employee>();
        while (await reader.ReadAsync(cancellationToken))
        {
            employees.Add(new Employee(
                reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                reader.GetString(reader.GetOrdinal("Name")),
                reader.GetDateTime(reader.GetOrdinal("DOB")),
                reader.GetString(reader.GetOrdinal("Address"))));
        }

        return employees;
    }

    public async Task<Employee?> GetByIdAsync(int employeeId, CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT EmployeeId, Name, DOB, Address
                           FROM Employee
                           WHERE EmployeeId = @EmployeeId;
                           """;

        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@EmployeeId", employeeId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new Employee(
            reader.GetInt32(reader.GetOrdinal("EmployeeId")),
            reader.GetString(reader.GetOrdinal("Name")),
            reader.GetDateTime(reader.GetOrdinal("DOB")),
            reader.GetString(reader.GetOrdinal("Address")));
    }

    public async Task<IReadOnlyList<EmployeeTask>> SaveTasksByEmployeeAsync(
        int employeeId,
        IReadOnlyList<EmployeeTask> tasks,
        CancellationToken cancellationToken)
    {
        const string sql = """
                           INSERT INTO EmployeeTask (EmployeeId, Name, Description, DueDate)
                           OUTPUT INSERTED.TaskId, INSERTED.EmployeeId, INSERTED.Name, INSERTED.Description, INSERTED.DueDate
                           VALUES (@EmployeeId, @Name, @Description, @DueDate);
                           """;

        await using var connection = new SqlConnection(GetConnectionString());
        await connection.OpenAsync(cancellationToken);

        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        var savedTasks = new List<EmployeeTask>(tasks.Count);

        foreach (var task in tasks)
        {
            await using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
            command.Parameters.AddWithValue("@EmployeeId", employeeId);
            command.Parameters.AddWithValue("@Name", task.Name);
            command.Parameters.AddWithValue("@Description", task.Description);
            command.Parameters.AddWithValue("@DueDate", task.DueDate);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                savedTasks.Add(new EmployeeTask(
                    reader.GetInt32(reader.GetOrdinal("TaskId")),
                    reader.GetInt32(reader.GetOrdinal("EmployeeId")),
                    reader.GetString(reader.GetOrdinal("Name")),
                    reader.GetString(reader.GetOrdinal("Description")),
                    reader.GetDateTime(reader.GetOrdinal("DueDate"))));
            }

            await reader.CloseAsync();
        }

        await transaction.CommitAsync(cancellationToken);
        return savedTasks;
    }

    private string GetConnectionString()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Missing connection string 'DefaultConnection'.");
        }

        return connectionString;
    }
}
