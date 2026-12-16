using BankSystem.Domain.Entities;

namespace BankSystem.Application.Abstractions.Security;

public interface ITokenService
{
    string CreateAccessToken(User user, IEnumerable<string> roles);
    string GenerateRefreshToken();
    string HashToken(string token);
}
