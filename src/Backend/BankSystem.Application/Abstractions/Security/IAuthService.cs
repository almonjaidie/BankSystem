using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Auth;

namespace BankSystem.Application.Abstractions.Security;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request, string? ipAddress = null, CancellationToken ct = default);
    Task<Result<AuthResponse>> RefreshAsync(RefreshRequest request, string? ipAddress = null, CancellationToken ct = default);
}
