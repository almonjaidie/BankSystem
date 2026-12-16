using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class CreateAccountPage : ContentPage
{
    private readonly BankingService _banking;
    public CreateAccountPage(BankingService banking) { InitializeComponent(); _banking = banking; TypePicker.SelectedIndex = 0; }

    private async void OnCreateClicked(object? sender, EventArgs e)
    {
        try
        {
            Busy.IsVisible = Busy.IsRunning = true; MessageLabel.TextColor = Color.FromArgb("#A7BDB2"); MessageLabel.Text = "";
            var type = (TypePicker.SelectedIndex == 1) ? 2 : 1;
            var currency = (CurrencyEntry.Text ?? "USD").Trim().ToUpperInvariant();
            if (currency.Length != 3) { MessageLabel.TextColor = Colors.Red; MessageLabel.Text = "Currency must be 3 letters."; return; }
            var acc = await _banking.CreateAccountAsync(type, currency);
            MessageLabel.TextColor = Color.FromArgb("#34D399");
            MessageLabel.Text = $"Account created: {acc?.AccountNumber} ({acc?.Currency})";
        }
        catch (Exception ex) { MessageLabel.TextColor = Colors.Red; MessageLabel.Text = ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }
}

