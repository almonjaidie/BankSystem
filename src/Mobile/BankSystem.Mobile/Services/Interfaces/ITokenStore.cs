namespace BankSystem.Mobile.Services.Interfaces;

public interface ITokenStore
{
    Task SetAsync(string accessToken, string refreshToken);
    Task<string?> GetAccessTokenAsync();
    Task<string?> GetRefreshTokenAsync();
    Task ClearAsync();
}
