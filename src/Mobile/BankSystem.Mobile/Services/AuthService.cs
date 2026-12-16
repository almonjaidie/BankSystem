using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services.Interfaces;

namespace BankSystem.Mobile.Services;

public sealed class AuthService(ApiClient api, ITokenStore tokenStore)
{
    public async Task<bool> LoginAsync(string email, string password)
    {
        var res = await api.PostAsync<LoginRequest, AuthResponse>("api/v1/auth/login", new LoginRequest(email, password));
        if (res is null) return false;
        await tokenStore.SetAsync(res.AccessToken, res.RefreshToken);
        return true;
    }

    public async Task<bool> RegisterAsync(string email, string password, string firstName, string lastName, string? phone = null)
    {
        var res = await api.PostAsync<RegisterRequest, AuthResponse>("api/v1/auth/register", new RegisterRequest(email, password, firstName, lastName, phone));
        if (res is null) return false;
        await tokenStore.SetAsync(res.AccessToken, res.RefreshToken);
        return true;
    }

    public async Task<bool> IsLoggedInAsync() => !string.IsNullOrWhiteSpace(await tokenStore.GetAccessTokenAsync());
    public Task LogoutAsync() => tokenStore.ClearAsync();
}
