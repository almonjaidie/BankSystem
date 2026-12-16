using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class DashboardPage : ContentPage
{
    private readonly BankingService _banking;
    public DashboardPage(BankingService banking)
    {
        InitializeComponent();
        _banking = banking;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            Busy.IsVisible = Busy.IsRunning = true;
            ErrorLabel.Text = "";
            AccountsList.Children.Clear();
            var accounts = await _banking.GetAccountsAsync() ?? [];
            TotalBalanceLabel.Text = accounts.Sum(a => a.AvailableBalance).ToString("C2");
            SummaryLabel.Text = $"{accounts.Length} account(s) • Updated {DateTime.Now:t}";
            if (accounts.Length == 0)
            {
                AccountsList.Children.Add(new Border
                {
                    Stroke = Color.FromArgb("#21A7F3D0"),
                    BackgroundColor = Color.FromArgb("#10382A"),
                    Padding = 16,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 18 },
                    Content = new Label
                    {
                        Text = "No accounts yet. Create one from Account Management.",
                        TextColor = Color.FromArgb("#A7BDB2")
                    }
                });
                return;
            }
            foreach (var a in accounts)
            {
                AccountsList.Children.Add(new Border
                {
                    Stroke = Color.FromArgb("#21A7F3D0"),
                    BackgroundColor = Color.FromArgb("#10382A"),
                    Padding = 16,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 18 },
                    Content = new VerticalStackLayout
                    {
                        Spacing = 6,
                        Children =
                        {
                            new Label { Text = $"{UiFormat.AccountType(a.AccountType)} • {a.AccountNumber}", FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#F8FAFC") },
                            new Label { Text = $"Status: {UiFormat.AccountStatus(a.Status)}  |  {a.Currency}", TextColor = Color.FromArgb("#A7BDB2"), FontSize = 13 },
                            new Label { Text = a.AvailableBalance.ToString("C2"), FontSize = 24, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#34D399") }
                        }
                    }
                });
            }
        }
        catch (Exception ex) { ErrorLabel.Text = $"Could not load dashboard: {ex.Message}"; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }

    private async void OnTransferClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//TransferPage");
    private async void OnDepositClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(DepositPage));
    private async void OnWithdrawClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(WithdrawPage));
    private async void OnKycClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//KycPage");
    private async void OnAccountsClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync("//AccountsPage");
}
