using DevExpress.WebApi.Exporting;
using Microsoft.AspNetCore.Mvc;

namespace DevExpress.WebApi.Controllers;

[ApiController]
[Route("api/exports")]
public sealed class ExportsController(ExportDocumentService exportService) : ControllerBase
{
    private readonly ExportDocumentService _exportService = exportService;

    [HttpGet("{dataset}/{format}")]
    public async Task<IActionResult> ExportData(
        string dataset,
        string format,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<ExportFormat>(format, true, out var exportFormat))
        {
            return BadRequest("Unsupported export format.");
        }

        ExportResult result;

        switch (dataset.ToLowerInvariant())
        {
            case "projects":
                result = await _exportService.ExportProjectsAsync(exportFormat, cancellationToken);
                break;
            case "customers":
                result = await _exportService.ExportCustomersAsync(exportFormat, cancellationToken);
                break;
            case "workitems":
                result = await _exportService.ExportWorkItemsAsync(exportFormat, cancellationToken);
                break;
            case "dashboard":
                result = await _exportService.ExportDashboardAsync(exportFormat, cancellationToken);
                break;
            default:
                return BadRequest("Unsupported dataset.");
        }

        return File(result.Content, result.ContentType, result.FileName);
    }
}
