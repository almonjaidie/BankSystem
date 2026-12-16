using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class TransferPage : ContentPage
{
    private readonly BankingService _banking;
    private List<AccountResponse> _accounts = new();
    public TransferPage(BankingService banking) { InitializeComponent(); _banking = banking; }
    protected override async void OnAppearing() { base.OnAppearing(); await LoadAccounts(); }
    private async Task LoadAccounts()
    {
        try { _accounts = (await _banking.GetAccountsAsync() ?? []).ToList(); SourcePicker.ItemsSource = _accounts.Select(a => $"{UiFormat.AccountType(a.AccountType)} - {a.AccountNumber} ({a.AvailableBalance:N2})").ToList(); }
        catch (Exception ex) { MessageLabel.TextColor = Colors.Red; MessageLabel.Text = ex.Message; }
    }
    private async void OnTransferClicked(object? sender, EventArgs e)
    {
        try
        {
            Busy.IsVisible = Busy.IsRunning = true; MessageLabel.Text = "";
            if (SourcePicker.SelectedIndex < 0) { MessageLabel.TextColor=Colors.Red; MessageLabel.Text="Select source account."; return; }
            if (!Guid.TryParse(DestinationEntry.Text?.Trim(), out var destId)) { MessageLabel.TextColor=Colors.Red; MessageLabel.Text="Enter a valid destination account ID (GUID)."; return; }
            if (!decimal.TryParse(AmountEntry.Text, out var amount) || amount <= 0) { MessageLabel.TextColor=Colors.Red; MessageLabel.Text="Enter a valid amount."; return; }
            var r = await _banking.TransferAsync(_accounts[SourcePicker.SelectedIndex].AccountId, destId, amount, DescriptionEntry.Text);
            if (r != null) AppSession.AddReceipt(r);
            MessageLabel.TextColor = Color.FromArgb("#34D399");
            MessageLabel.Text = $"Transfer submitted. Ref: {r?.ExternalReference} Status: {UiFormat.TxStatus(r?.Status ?? 0)} Amount: {r?.Amount:N2}";
            await LoadAccounts();
        }
        catch (Exception ex) { MessageLabel.TextColor = Colors.Red; MessageLabel.Text = ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }

    private async void OnBeneficiariesClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(BeneficiariesPage));
}

