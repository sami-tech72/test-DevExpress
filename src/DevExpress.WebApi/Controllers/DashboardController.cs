using DevExpress.Application.Dto;
using DevExpress.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevExpress.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DashboardController(PortfolioService portfolioService) : ControllerBase
{
    private readonly PortfolioService _portfolioService = portfolioService;

    [HttpGet]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary(CancellationToken cancellationToken)
    {
        var summary = await _portfolioService.GetDashboardSummaryAsync(cancellationToken);
        return Ok(summary);
    }
}
