using DevExpress.Application.Dto;
using DevExpress.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevExpress.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EmployeesController(EmployeeService employeeService) : ControllerBase
{
    private readonly EmployeeService _employeeService = employeeService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> GetEmployees(CancellationToken cancellationToken)
    {
        var employees = await _employeeService.GetEmployeesAsync(cancellationToken);
        return Ok(employees);
    }

    [HttpGet("{employeeId:int}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployee(int employeeId, CancellationToken cancellationToken)
    {
        var employee = await _employeeService.GetEmployeeAsync(employeeId, cancellationToken);
        return employee is null ? NotFound() : Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> SaveEmployee(
        SaveEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _employeeService.SaveEmployeeAsync(request, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => CreatedAtAction(
                nameof(GetEmployee),
                new { employeeId = result.Value!.EmployeeId },
                result.Value),
            ServiceResultStatus.ValidationFailed => BadRequest(result.Error),
            _ => BadRequest()
        };
    }

    [HttpPost("tasks")]
    public async Task<ActionResult<IReadOnlyList<EmployeeTaskDto>>> SaveTaskByEmployee(
        SaveTaskByEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _employeeService.SaveTaskByEmployeeAsync(request, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            ServiceResultStatus.ValidationFailed => BadRequest(result.Error),
            _ => BadRequest()
        };
    }
}
