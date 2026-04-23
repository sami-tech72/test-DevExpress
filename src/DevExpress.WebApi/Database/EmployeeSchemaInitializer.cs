using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace DevExpress.WebApi.Database;

public sealed class EmployeeSchemaInitializer(
    IConfiguration configuration,
    IWebHostEnvironment environment,
    ILogger<EmployeeSchemaInitializer> logger)
{
    private readonly IConfiguration _configuration = configuration;
    private readonly IWebHostEnvironment _environment = environment;
    private readonly ILogger<EmployeeSchemaInitializer> _logger = logger;

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Missing connection string 'DefaultConnection'.");
        }

        var scriptPath = Path.Combine(_environment.ContentRootPath, "Database", "employee-schema.sql");
        if (!File.Exists(scriptPath))
        {
            throw new FileNotFoundException($"Schema script not found: {scriptPath}");
        }

        var script = await File.ReadAllTextAsync(scriptPath, cancellationToken);
        var batches = Regex
            .Split(script, @"^\s*GO\s*$", RegexOptions.Multiline)
            .Where(batch => !string.IsNullOrWhiteSpace(batch))
            .ToList();

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        foreach (var batch in batches)
        {
            await using var command = new SqlCommand(batch, connection);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        _logger.LogInformation("Employee database schema initialized successfully.");
    }
}
