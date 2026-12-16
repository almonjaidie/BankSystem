using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class RegisterPage : ContentPage
{
    private readonly AuthService _auth;
    public RegisterPage(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        ErrorLabel.Text = "";
        if (string.IsNullOrWhiteSpace(FirstName.Text) || string.IsNullOrWhiteSpace(LastName.Text) ||
            string.IsNullOrWhiteSpace(Email.Text) || string.IsNullOrWhiteSpace(Password.Text))
        { ErrorLabel.Text = "Please complete all required fields."; return; }
        if ((Password.Text ?? "").Length < 8) { ErrorLabel.Text = "Password must be at least 8 characters."; return; }

        try
        {
            Busy.IsVisible = Busy.IsRunning = true;
            var ok = await _auth.RegisterAsync(Email.Text!.Trim(), Password.Text!, FirstName.Text!.Trim(), LastName.Text!.Trim(), Phone.Text?.Trim());
            if (ok) await Shell.Current.GoToAsync("//DashboardPage");
            else ErrorLabel.Text = "Registration failed. Please check your details.";
        }
        catch (Exception ex) { ErrorLabel.Text = ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }

    private async void OnBackClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//LoginPage");
}
