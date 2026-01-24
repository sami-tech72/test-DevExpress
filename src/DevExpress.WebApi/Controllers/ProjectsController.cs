using DevExpress.Application.Dto;
using DevExpress.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevExpress.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProjectsController(PortfolioService portfolioService) : ControllerBase
{
    private readonly PortfolioService _portfolioService = portfolioService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProjectDto>>> GetProjects(CancellationToken cancellationToken)
    {
        var projects = await _portfolioService.GetProjectsAsync(cancellationToken);
        return Ok(projects);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProjectDto>> GetProject(Guid id, CancellationToken cancellationToken)
    {
        var project = await _portfolioService.GetProjectAsync(id, cancellationToken);
        return project is null ? NotFound() : Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> CreateProject(
        CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _portfolioService.CreateProjectAsync(request, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => CreatedAtAction(nameof(GetProject), new { id = result.Value!.Id }, result.Value),
            ServiceResultStatus.ValidationFailed => BadRequest(result.Error),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProjectDto>> UpdateProject(
        Guid id,
        UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _portfolioService.UpdateProjectAsync(id, request, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => Ok(result.Value),
            ServiceResultStatus.ValidationFailed => BadRequest(result.Error),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProject(Guid id, CancellationToken cancellationToken)
    {
        var result = await _portfolioService.DeleteProjectAsync(id, cancellationToken);
        return result.Status switch
        {
            ServiceResultStatus.Success => NoContent(),
            ServiceResultStatus.NotFound => NotFound(result.Error),
            _ => BadRequest()
        };
    }
}
