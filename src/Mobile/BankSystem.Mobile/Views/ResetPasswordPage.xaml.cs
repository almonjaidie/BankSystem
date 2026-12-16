namespace BankSystem.Mobile.Views;

public partial class ResetPasswordPage : ContentPage
{
    public ResetPasswordPage() { InitializeComponent(); }
    private void OnResetClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NewPassword.Text) || NewPassword.Text.Length < 8) { MessageLabel.Text = "Password must be at least 8 characters."; return; }
        if (NewPassword.Text != ConfirmPassword.Text) { MessageLabel.Text = "Passwords do not match."; return; }
        MessageLabel.Text = "Reset password API is not implemented in the backend yet. Password was not changed.";
    }
}
