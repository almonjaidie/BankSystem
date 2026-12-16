namespace BankSystem.Mobile.Views;

public partial class ForgotPasswordPage : ContentPage
{
    public ForgotPasswordPage() { InitializeComponent(); }
    private void OnSendClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text)) { MessageLabel.Text = "Please enter your email."; return; }
        MessageLabel.Text = "Password reset endpoint is not implemented in the backend yet. No reset email was sent.";
    }
    private async void OnBackClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//LoginPage");
}
