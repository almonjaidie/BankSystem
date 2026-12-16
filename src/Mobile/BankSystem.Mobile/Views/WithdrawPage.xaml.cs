using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class WithdrawPage : ContentPage
{
    private readonly BankingService _banking;
    private List<AccountResponse> _accounts = new();
    public WithdrawPage(BankingService banking) { InitializeComponent(); _banking = banking; }
    protected override async void OnAppearing() { base.OnAppearing(); await LoadAccounts(); }
    private async Task LoadAccounts()
    {
        try { _accounts = (await _banking.GetAccountsAsync() ?? []).ToList(); AccountPicker.ItemsSource = _accounts.Select(a => $"{UiFormat.AccountType(a.AccountType)} - {a.AccountNumber} ({a.AvailableBalance:N2})").ToList(); }
        catch (Exception ex) { MessageLabel.TextColor = Colors.Red; MessageLabel.Text = ex.Message; }
    }
    private async void OnWithdrawClicked(object? sender, EventArgs e)
    {
        try
        {
            Busy.IsVisible = Busy.IsRunning = true; MessageLabel.Text = "";
            if (AccountPicker.SelectedIndex < 0) { MessageLabel.TextColor=Colors.Red; MessageLabel.Text="Select an account."; return; }
            if (!decimal.TryParse(AmountEntry.Text, out var amount) || amount <= 0) { MessageLabel.TextColor=Colors.Red; MessageLabel.Text="Enter a valid amount."; return; }
            var r = await _banking.WithdrawAsync(_accounts[AccountPicker.SelectedIndex].AccountId, amount, DescriptionEntry.Text);
            if (r != null) AppSession.AddReceipt(r);
            MessageLabel.TextColor = Color.FromArgb("#34D399");
            MessageLabel.Text = $"Withdrawal successful. Ref: {r?.ExternalReference} Status: {UiFormat.TxStatus(r?.Status ?? 0)}";
            await LoadAccounts();
        }
        catch (Exception ex) { MessageLabel.TextColor = Colors.Red; MessageLabel.Text = ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }
}

