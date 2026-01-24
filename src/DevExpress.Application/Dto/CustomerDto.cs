namespace DevExpress.Application.Dto;

public sealed record CustomerDto(
    Guid Id,
    string Name,
    string Industry,
    string Region,
    string AccountManager,
    int ActiveProjects,
    decimal ActiveBudget,
    string CustomerSince);
