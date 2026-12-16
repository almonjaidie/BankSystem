using BankSystem.Mobile.Services.Interfaces;

namespace BankSystem.Mobile.Services;

public sealed class TokenStore : ITokenStore
{
    private const string AccessKey = "auth_access_token";
    private const string RefreshKey = "auth_refresh_token";

    public async Task SetAsync(string accessToken, string refreshToken)
    {
        await SecureStorage.Default.SetAsync(AccessKey, accessToken);
        await SecureStorage.Default.SetAsync(RefreshKey, refreshToken);
    }

    public Task<string?> GetAccessTokenAsync() => SecureStorage.Default.GetAsync(AccessKey);
    public Task<string?> GetRefreshTokenAsync() => SecureStorage.Default.GetAsync(RefreshKey);

    public Task ClearAsync()
    {
        SecureStorage.Default.Remove(AccessKey);
        SecureStorage.Default.Remove(RefreshKey);
        return Task.CompletedTask;
    }
}
