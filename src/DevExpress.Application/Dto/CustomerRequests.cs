namespace DevExpress.Application.Dto;

public sealed record CreateCustomerRequest(
    string Name,
    string Industry,
    string Region,
    string AccountManager);

public sealed record UpdateCustomerRequest(
    string Name,
    string Industry,
    string Region,
    string AccountManager);
