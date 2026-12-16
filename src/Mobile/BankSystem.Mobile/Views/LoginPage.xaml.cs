using BankSystem.Mobile.ViewModels;

namespace BankSystem.Mobile.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private async void OnForgotClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//ForgotPasswordPage");
    private async void OnRegisterClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//RegisterPage");
}
