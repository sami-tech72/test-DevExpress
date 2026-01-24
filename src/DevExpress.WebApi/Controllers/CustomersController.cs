using DevExpress.Application.Dto;
using DevExpress.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevExpress.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController(PortfolioService portfolioService) : ControllerBase
{
    private readonly PortfolioService _portfolioService = portfolioService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetCustomers(CancellationToken cancellationToken)
    {
        var customers = await _portfolioService.GetCustomersAsync(cancellationToken);
        return Ok(customers);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerDto>> GetCustomer(Guid id, CancellationToken cancellationToken)
    {
        var customer = await _portfolioService.GetCustomerAsync(id, cancellationToken);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _portfolioService.CreateCustomerAsync(request, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => CreatedAtAction(nameof(GetCustomer), new { id = result.Value!.Id }, result.Value),
            ServiceResultStatus.ValidationFailed => BadRequest(result.Error),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CustomerDto>> UpdateCustomer(
        Guid id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _portfolioService.UpdateCustomerAsync(id, request, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            ServiceResultStatus.ValidationFailed => BadRequest(result.Error),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCustomer(Guid id, CancellationToken cancellationToken)
    {
        var result = await _portfolioService.DeleteCustomerAsync(id, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => NoContent(),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }
}
