namespace BankSystem.Application.Common;

public sealed record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static Error NotFound(string entity, string id) => new("NotFound", $"{entity} '{id}' was not found.");
    public static Error Validation(string message) => new("Validation", message);
    public static Error Unauthorized(string message = "Unauthorized.") => new("Unauthorized", message);
    public static Error Forbidden(string message = "Forbidden.") => new("Forbidden", message);
    public static Error Conflict(string message) => new("Conflict", message);
    public static Error Unexpected(string message = "An unexpected error occurred.") => new("Unexpected", message);
}
