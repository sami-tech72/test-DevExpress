using DevExpress.Application.Dto;
using DevExpress.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevExpress.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WorkItemsController(PortfolioService portfolioService) : ControllerBase
{
    private readonly PortfolioService _portfolioService = portfolioService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WorkItemDto>>> GetWorkItems(CancellationToken cancellationToken)
    {
        var workItems = await _portfolioService.GetWorkItemsAsync(cancellationToken);
        return Ok(workItems);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkItemDto>> GetWorkItem(Guid id, CancellationToken cancellationToken)
    {
        var workItem = await _portfolioService.GetWorkItemAsync(id, cancellationToken);
        return workItem is null ? NotFound() : Ok(workItem);
    }

    [HttpPost]
    public async Task<ActionResult<WorkItemDto>> CreateWorkItem(
        CreateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _portfolioService.CreateWorkItemAsync(request, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => CreatedAtAction(nameof(GetWorkItem), new { id = result.Value!.Id }, result.Value),
            ServiceResultStatus.ValidationFailed => BadRequest(result.Error),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WorkItemDto>> UpdateWorkItem(
        Guid id,
        UpdateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _portfolioService.UpdateWorkItemAsync(id, request, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            ServiceResultStatus.ValidationFailed => BadRequest(result.Error),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteWorkItem(Guid id, CancellationToken cancellationToken)
    {
        var result = await _portfolioService.DeleteWorkItemAsync(id, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => NoContent(),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }
}
