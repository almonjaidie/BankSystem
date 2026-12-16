using BankSystem.Application.Abstractions;
using BankSystem.Application.Abstractions.Security;
using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Auth;
using BankSystem.Domain.Entities;
using BankSystem.Infrastructure.Security;
using BankSystem.Infrastructure.SqlServer.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BankSystem.Infrastructure.SqlServer.Services;

public sealed class AuthService(
    SqlServerDbContext db,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IDateTimeProvider clock,
    IOptions<JwtOptions> jwtOptions) : IAuthService
{
    private readonly JwtOptions _jwt = jwtOptions.Value;

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(request.Password))
            return Result.Failure<AuthResponse>(Error.Validation("Email and password are required."));
        if (request.Password.Length < 8)
            return Result.Failure<AuthResponse>(Error.Validation("Password must be at least 8 characters."));

        var normalized = email.ToUpperInvariant();
        if (await db.Users.AnyAsync(x => x.NormalizedEmail == normalized, ct))
            return Result.Failure<AuthResponse>(Error.Conflict("An account with this email already exists."));

        var role = await db.Roles.FirstOrDefaultAsync(x => x.NormalizedName == "CUSTOMER", ct);
        if (role is null)
        {
            role = new Role("Customer", "Default customer role");
            db.Roles.Add(role);
        }

        var user = new User(email, passwordHasher.Hash(request.Password), request.PhoneNumber);
        db.Users.Add(user);
        db.UserRoles.Add(new UserRole(user.Id, role.Id));

        var tokens = await IssueTokensAsync(user, [role.Name], null, null, ct);
        await db.SaveChangesAsync(ct);
        return Result.Success(tokens);
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, string? ipAddress = null, CancellationToken ct = default)
    {
        var normalized = request.Email.Trim().ToUpperInvariant();
        var user = await db.Users.Include(x => x.UserRoles).ThenInclude(x => x.Role)
            .FirstOrDefaultAsync(x => x.NormalizedEmail == normalized, ct);

        if (user is null)
            return Result.Failure<AuthResponse>(Error.Unauthorized("Invalid credentials."));

        if (user.LockoutEndUtc.HasValue && user.LockoutEndUtc.Value > clock.UtcNow)
            return Result.Failure<AuthResponse>(Error.Forbidden("Account is temporarily locked. Try again later."));

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.RecordFailedLogin(clock.UtcNow);
            await db.SaveChangesAsync(ct);
            return Result.Failure<AuthResponse>(Error.Unauthorized("Invalid credentials."));
        }

        user.RecordSuccessfulLogin(clock.UtcNow);
        var roles = GetRoles(user);
        var tokens = await IssueTokensAsync(user, roles, ipAddress, request.DeviceId, ct);
        await db.SaveChangesAsync(ct);
        return Result.Success(tokens);
    }

    public async Task<Result<AuthResponse>> RefreshAsync(RefreshRequest request, string? ipAddress = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
            return Result.Failure<AuthResponse>(Error.Validation("Refresh token is required."));

        var hash = tokenService.HashToken(request.RefreshToken);
        var token = await db.RefreshTokens.Include(x => x.User).ThenInclude(x => x!.UserRoles).ThenInclude(x => x.Role)
            .FirstOrDefaultAsync(x => x.TokenHash == hash, ct);

        if (token is null || token.RevokedAtUtc is not null || token.ExpiresAtUtc <= clock.UtcNow || token.User is null)
            return Result.Failure<AuthResponse>(Error.Unauthorized("Invalid or expired refresh token."));

        var user = token.User;
        var roles = GetRoles(user);
        var newTokens = await IssueTokensAsync(user, roles, ipAddress, request.DeviceId, ct);
        token.Revoke(clock.UtcNow, ipAddress, tokenService.HashToken(newTokens.RefreshToken));
        await db.SaveChangesAsync(ct);
        return Result.Success(newTokens);
    }

    private async Task<AuthResponse> IssueTokensAsync(User user, IReadOnlyList<string> roles, string? ip, string? deviceId, CancellationToken ct)
    {
        var access = tokenService.CreateAccessToken(user, roles);
        var refresh = tokenService.GenerateRefreshToken();
        var entity = new RefreshToken(user.Id, tokenService.HashToken(refresh), clock.UtcNow.AddDays(_jwt.RefreshTokenDays), deviceId, ip);
        db.RefreshTokens.Add(entity);
        await Task.CompletedTask;
        return new AuthResponse(access, refresh, clock.UtcNow.AddMinutes(_jwt.AccessTokenMinutes), user.Id, user.Email, roles);
    }

    private static IReadOnlyList<string> GetRoles(User user)
    {
        var roles = user.UserRoles.Select(x => x.Role?.Name).Where(x => !string.IsNullOrWhiteSpace(x)).Cast<string>().Distinct().ToArray();
        return roles.Length == 0 ? ["Customer"] : roles;
    }
}
