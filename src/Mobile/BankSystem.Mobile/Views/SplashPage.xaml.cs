using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class SplashPage : ContentPage
{
    private readonly AuthService _auth;
    public SplashPage(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(900);
        if (await _auth.IsLoggedInAsync())
            await Shell.Current.GoToAsync("//DashboardPage");
        else
            await Shell.Current.GoToAsync("//WelcomePage");
    }
}
