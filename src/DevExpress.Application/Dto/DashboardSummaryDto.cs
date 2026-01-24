namespace DevExpress.Application.Dto;

public sealed record DashboardSummaryDto(
    int ActiveProjects,
    int CompletedProjects,
    decimal TotalBudget,
    decimal BudgetSpent,
    int OpenWorkItems,
    IReadOnlyList<StatusBreakdownDto> ProjectStatusBreakdown,
    IReadOnlyList<RegionSummaryDto> CustomerRegions,
    IReadOnlyList<DeliveryTrendPointDto> DeliveryTrend,
    IReadOnlyList<TeamUtilizationDto> TeamUtilization,
    IReadOnlyList<MilestoneDto> Milestones,
    IReadOnlyList<AlertDto> Alerts);

public sealed record StatusBreakdownDto(string Status, int Count, decimal Budget);

public sealed record RegionSummaryDto(string Region, int CustomerCount, decimal ActiveBudget);

public sealed record DeliveryTrendPointDto(string Month, int Planned, int Delivered);

public sealed record TeamUtilizationDto(string Squad, int Utilization, int Capacity);

public sealed record MilestoneDto(string Title, string StartDate, string EndDate, string Owner);

public sealed record AlertDto(string Title, string Severity, string Detail);
