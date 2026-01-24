using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using DevExpress.Application.Dto;
using DevExpress.Application.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace DevExpress.WebApi.Exporting;

public sealed class ExportDocumentService(PortfolioService portfolioService)
{
    private static readonly string[] ProjectColumns =
    {
        "Program",
        "Customer",
        "Status",
        "Start Date",
        "Target Date",
        "Budget",
        "Spent",
        "Progress (%)",
        "Executive Sponsor"
    };

    private static readonly string[] CustomerColumns =
    {
        "Customer",
        "Region",
        "Industry",
        "Active Projects",
        "Active Budget",
        "Customer Since"
    };

    private static readonly string[] WorkItemColumns =
    {
        "Program",
        "Work Item",
        "Type",
        "Status",
        "Owner",
        "Due Date",
        "Priority"
    };

    private static readonly string[] OverviewColumns = new[] { "Metric", "Value" };
    private static readonly string[] StatusColumns = new[] { "Status", "Count", "Budget" };
    private static readonly string[] RegionColumns = new[] { "Region", "Customers", "Active Budget" };
    private static readonly string[] TrendColumns = new[] { "Month", "Planned", "Delivered" };
    private static readonly string[] UtilizationColumns = new[] { "Squad", "Utilization (%)", "Capacity" };
    private static readonly string[] MilestoneColumns = new[] { "Milestone", "Start Date", "End Date", "Owner" };
    private static readonly string[] AlertColumns = new[] { "Title", "Severity", "Detail" };

    private readonly PortfolioService _portfolioService = portfolioService;
    private readonly CultureInfo _culture = CultureInfo.GetCultureInfo("en-US");

    public async Task<ExportResult> ExportProjectsAsync(ExportFormat format, CancellationToken cancellationToken)
    {
        var projects = await _portfolioService.GetProjectsAsync(cancellationToken);
        var table = BuildProjectsTable(projects);
        return BuildExportResult("projects", format, new ExportTable[] { table });
    }

    public async Task<ExportResult> ExportCustomersAsync(ExportFormat format, CancellationToken cancellationToken)
    {
        var customers = await _portfolioService.GetCustomersAsync(cancellationToken);
        var table = BuildCustomersTable(customers);
        return BuildExportResult("customers", format, new ExportTable[] { table });
    }

    public async Task<ExportResult> ExportWorkItemsAsync(ExportFormat format, CancellationToken cancellationToken)
    {
        var workItems = await _portfolioService.GetWorkItemsAsync(cancellationToken);
        var table = BuildWorkItemsTable(workItems);
        return BuildExportResult("workitems", format, new ExportTable[] { table });
    }

    public async Task<ExportResult> ExportDashboardAsync(ExportFormat format, CancellationToken cancellationToken)
    {
        var summary = await _portfolioService.GetDashboardSummaryAsync(cancellationToken);
        var tables = BuildDashboardTables(summary);
        return BuildExportResult("dashboard", format, tables);
    }

    private ExportTable BuildProjectsTable(IReadOnlyList<ProjectDto> projects)
    {
        var rows = projects
            .Select(project => new[]
            {
                project.Name ?? "",
                project.CustomerName ?? "",
                project.Status ?? "",
                FormatDate(project.StartDate),
                FormatDate(project.TargetDate),
                project.Budget.ToString("C", _culture),
                project.Spent.ToString("C", _culture),
                project.Progress.ToString(_culture),
                project.ExecutiveSponsor ?? ""
            })
            .ToList<IReadOnlyList<string>>();

        return new ExportTable("Projects", ProjectColumns, rows);
    }

    private ExportTable BuildCustomersTable(IReadOnlyList<CustomerDto> customers)
    {
        var rows = customers
            .Select(customer => new[]
            {
                customer.Name ?? "",
                customer.Region ?? "",
                customer.Industry ?? "",
                customer.ActiveProjects.ToString(_culture),
                customer.ActiveBudget.ToString("C", _culture),
                FormatDate(customer.CustomerSince)
            })
            .ToList<IReadOnlyList<string>>();

        return new ExportTable("Customers", CustomerColumns, rows);
    }

    // NOTE: removed 'static' because it uses _culture + FormatDate (instance members)
    private ExportTable BuildWorkItemsTable(IReadOnlyList<WorkItemDto> workItems)
    {
        var rows = workItems
            .Select(item => (IReadOnlyList<string>)new[]
            {
                item.ProjectName ?? "",
                item.Title ?? "",
                item.Type ?? "",
                item.Status ?? "",
                item.Assignee ?? "",
                FormatDate(item.DueDate),
                item.Priority.ToString(_culture)
            })
            .ToList();

        return new ExportTable("Work Items", WorkItemColumns, rows);
    }

    private List<ExportTable> BuildDashboardTables(DashboardSummaryDto summary)
    {
        var overviewRows = new List<IReadOnlyList<string>>
        {
            new[] { "Active projects", summary.ActiveProjects.ToString(_culture) },
            new[] { "Completed projects", summary.CompletedProjects.ToString(_culture) },
            new[] { "Total budget", summary.TotalBudget.ToString("C", _culture) },
            new[] { "Budget spent", summary.BudgetSpent.ToString("C", _culture) },
            new[] { "Open work items", summary.OpenWorkItems.ToString(_culture) }
        };

        var statusRows = summary.ProjectStatusBreakdown
            .Select(item => new[]
            {
                item.Status ?? "",
                item.Count.ToString(_culture),
                item.Budget.ToString("C", _culture)
            })
            .ToList<IReadOnlyList<string>>();

        var regionRows = summary.CustomerRegions
            .Select(item => new[]
            {
                item.Region ?? "",
                item.CustomerCount.ToString(_culture),
                item.ActiveBudget.ToString("C", _culture)
            })
            .ToList<IReadOnlyList<string>>();

        var trendRows = summary.DeliveryTrend
            .Select(item => new[]
            {
                item.Month ?? "",
                item.Planned.ToString(_culture),
                item.Delivered.ToString(_culture)
            })
            .ToList<IReadOnlyList<string>>();

        var utilizationRows = summary.TeamUtilization
            .Select(item => new[]
            {
                item.Squad ?? "",
                item.Utilization.ToString(_culture),
                item.Capacity.ToString(_culture)
            })
            .ToList<IReadOnlyList<string>>();

        var milestoneRows = summary.Milestones
            .Select(item => new[]
            {
                item.Title ?? "",
                item.StartDate ?? "",
                item.EndDate ?? "",
                item.Owner ?? ""
            })
            .ToList<IReadOnlyList<string>>();

        var alertRows = summary.Alerts
            .Select(item => new[]
            {
                item.Title ?? "",
                item.Severity ?? "",
                item.Detail ?? ""
            })
            .ToList<IReadOnlyList<string>>();

        return new List<ExportTable>
        {
            new ExportTable(
                "Portfolio Overview",
                OverviewColumns,
                overviewRows),
            new ExportTable(
                "Project Status Breakdown",
                StatusColumns,
                statusRows),
            new ExportTable(
                "Customer Regions",
                RegionColumns,
                regionRows),
            new ExportTable(
                "Delivery Trend",
                TrendColumns,
                trendRows),
            new ExportTable(
                "Team Utilization",
                UtilizationColumns,
                utilizationRows),
            new ExportTable(
                "Milestones",
                MilestoneColumns,
                milestoneRows),
            new ExportTable(
                "Leadership Alerts",
                AlertColumns,
                alertRows)
        };
    }

    private static ExportResult BuildExportResult(string datasetName, ExportFormat format, IReadOnlyList<ExportTable> tables)
    {
        return format switch
        {
            ExportFormat.Csv => new ExportResult(
                BuildCsv(tables),
                "text/csv",
                $"{datasetName}-export.csv"),
            ExportFormat.Xlsx => new ExportResult(
                BuildExcel(tables),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{datasetName}-export.xlsx"),
            ExportFormat.Pdf => new ExportResult(
                BuildPdf(tables),
                "application/pdf",
                $"{datasetName}-export.pdf"),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
        };
    }

    private static byte[] BuildCsv(IReadOnlyList<ExportTable> tables)
    {
        var builder = new StringBuilder();

        foreach (var table in tables)
        {
            builder.AppendLine(table.Title);
            builder.AppendLine(string.Join(',', table.Columns.Select(EscapeCsv)));

            foreach (var row in table.Rows)
            {
                builder.AppendLine(string.Join(',', row.Select(EscapeCsv)));
            }

            builder.AppendLine();
        }

        return Encoding.UTF8.GetBytes(builder.ToString());
    }

    private static byte[] BuildExcel(IReadOnlyList<ExportTable> tables)
    {
        using var workbook = new XLWorkbook();
        var usedSheetNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var table in tables)
        {
            var sheetName = SanitizeWorksheetName(table.Title, usedSheetNames);
            var worksheet = workbook.Worksheets.Add(sheetName);

            for (var columnIndex = 0; columnIndex < table.Columns.Count; columnIndex++)
            {
                var cell = worksheet.Cell(1, columnIndex + 1);
                cell.Value = table.Columns[columnIndex];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#f1f5f9");
            }

            for (var rowIndex = 0; rowIndex < table.Rows.Count; rowIndex++)
            {
                var row = table.Rows[rowIndex];
                for (var columnIndex = 0; columnIndex < row.Count; columnIndex++)
                {
                    worksheet.Cell(rowIndex + 2, columnIndex + 1).Value = row[columnIndex] ?? "";
                }
            }

            worksheet.Columns().AdjustToContents();
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static byte[] BuildPdf(IReadOnlyList<ExportTable> tables)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(32);
                page.Size(PageSizes.A4.Landscape());
                page.Content().Column(column =>
                {
                    foreach (var table in tables)
                    {
                        column.Item().PaddingBottom(12).Text(table.Title).FontSize(18).SemiBold();
                        column.Item().Element(element => BuildPdfTable(element, table));
                        column.Item().PaddingBottom(16);
                    }
                });
            });
        });

        return document.GeneratePdf();
    }

    private static void BuildPdfTable(IContainer container, ExportTable table)
    {
        container.Table(pdfTable =>
        {
            pdfTable.ColumnsDefinition(columns =>
            {
                foreach (var _ in table.Columns)
                {
                    columns.RelativeColumn();
                }
            });

            pdfTable.Header(header =>
            {
                foreach (var column in table.Columns)
                {
                    header.Cell().Element(HeaderCellStyle).Text(column);
                }
            });

            foreach (var row in table.Rows)
            {
                foreach (var value in row)
                {
                    pdfTable.Cell().Element(CellStyle).Text(value ?? "");
                }
            }
        });
    }

    private static IContainer HeaderCellStyle(IContainer container)
    {
        return container
            .PaddingVertical(4)
            .PaddingHorizontal(6)
            .Background("#e2e8f0")
            .BorderBottom(1)
            .BorderColor("#94a3b8")
            .DefaultTextStyle(text => text.SemiBold().FontSize(10));
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container
            .PaddingVertical(4)
            .PaddingHorizontal(6)
            .BorderBottom(1)
            .BorderColor("#e2e8f0")
            .DefaultTextStyle(text => text.FontSize(10));
    }

    private static string EscapeCsv(string value)
    {
        value ??= "";

        if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }

    // Added to fix mixed-type arrays (DateTime/int/string) -> always string for export
    private string FormatDate(object? value)
    {
        if (value is null) return "";

        if (value is DateTime dt)
            return dt.ToString("yyyy-MM-dd", _culture);

        if (value is DateTimeOffset dto)
            return dto.ToString("yyyy-MM-dd", _culture);

        if (value is string s)
            return s;

        return Convert.ToString(value, _culture) ?? "";
    }

    private static string SanitizeWorksheetName(string name, HashSet<string> usedNames)
    {
        var sanitized = new string(name.Where(character => !Path.GetInvalidFileNameChars().Contains(character)).ToArray());
        sanitized = sanitized.Length > 31 ? sanitized[..31] : sanitized;
        sanitized = string.IsNullOrWhiteSpace(sanitized) ? "Sheet" : sanitized;

        var baseName = sanitized;
        var counter = 1;
        while (!usedNames.Add(sanitized))
        {
            var suffix = $"_{counter}";
            var maxLength = 31 - suffix.Length;
            sanitized = $"{baseName[..Math.Min(baseName.Length, maxLength)]}{suffix}";
            counter++;
        }

        return sanitized;
    }
}
