namespace DevExpress.Application.Dto;

public enum ServiceResultStatus
{
    Success,
    NotFound,
    ValidationFailed
}

public sealed record ServiceResult<T>(ServiceResultStatus Status, T? Value, string? Error)
{
    public bool IsSuccess => Status == ServiceResultStatus.Success;

    public static ServiceResult<T> Success(T value) => new(ServiceResultStatus.Success, value, null);

    public static ServiceResult<T> NotFound(string? error = null) =>
        new(ServiceResultStatus.NotFound, default, error);

    public static ServiceResult<T> ValidationFailed(string error) =>
        new(ServiceResultStatus.ValidationFailed, default, error);
}
