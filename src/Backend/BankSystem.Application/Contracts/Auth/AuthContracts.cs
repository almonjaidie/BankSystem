namespace BankSystem.Application.Contracts.Auth;

public sealed record RegisterRequest(string Email, string Password, string FirstName, string LastName, string? PhoneNumber);
public sealed record LoginRequest(string Email, string Password, string? DeviceId);
public sealed record RefreshRequest(string RefreshToken, string? DeviceId);
public sealed record AuthResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAtUtc, Guid UserId, string Email, IReadOnlyList<string> Roles);
public sealed record MeResponse(Guid UserId, string Email, IReadOnlyList<string> Roles);
