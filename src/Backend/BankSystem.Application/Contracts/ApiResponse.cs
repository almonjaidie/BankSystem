namespace BankSystem.Application.Contracts;

public sealed record ApiResponse<T>(T? Data, ApiError? Error = null, string? CorrelationId = null)
{
    public bool Success => Error is null;
    public static ApiResponse<T> Ok(T data, string? correlationId = null) => new(data, null, correlationId);
    public static ApiResponse<T> Fail(string code, string message, string? correlationId = null) => new(default, new ApiError(code, message), correlationId);
}

public sealed record ApiError(string Code, string Message);
