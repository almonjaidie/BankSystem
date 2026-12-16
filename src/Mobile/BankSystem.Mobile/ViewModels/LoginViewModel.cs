using System.Windows.Input;
using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.ViewModels;

public sealed class LoginViewModel(AuthService auth) : BaseViewModel
{
    private string _email = "";
    private string _password = "";
    public string Email { get => _email; set => Set(ref _email, value); }
    public string Password { get => _password; set => Set(ref _password, value); }

    public ICommand LoginCommand => new Command(async () => await LoginAsync());
    public ICommand GoRegisterCommand => new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));

    private async Task LoginAsync()
    {
        if (IsBusy) return;
        IsBusy = true; Error = null;
        try
        {
            var ok = await auth.LoginAsync(Email, Password);
            if (ok) await Shell.Current.GoToAsync("//DashboardPage");
            else Error = "Login failed.";
        }
        catch (Exception ex) { Error = ex.Message; }
        finally { IsBusy = false; }
    }
}
