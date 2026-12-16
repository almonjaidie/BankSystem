namespace BankSystem.Mobile.Views;

public partial class ChangePasswordPage : ContentPage
{
    public ChangePasswordPage() { InitializeComponent(); }
    private void OnUpdateClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CurrentPassword.Text) || string.IsNullOrWhiteSpace(NewPassword.Text)) { MessageLabel.Text = "Please fill all fields."; return; }
        if (NewPassword.Text.Length < 8) { MessageLabel.Text = "New password must be at least 8 characters."; return; }
        if (NewPassword.Text != ConfirmPassword.Text) { MessageLabel.Text = "Passwords do not match."; return; }
        MessageLabel.Text = "Change-password API endpoint is not implemented in the backend yet. Password was not changed.";
    }
}
