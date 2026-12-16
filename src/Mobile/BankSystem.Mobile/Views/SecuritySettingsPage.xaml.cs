using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class SecuritySettingsPage : ContentPage
{
    private readonly AuthService _auth;
    public SecuritySettingsPage(AuthService auth) { InitializeComponent(); _auth = auth; }
    private async void OnChangePasswordClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(ChangePasswordPage));
    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        await _auth.LogoutAsync();
        await Shell.Current.GoToAsync("//WelcomePage");
    }
}
