using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class AccountsPage : ContentPage
{
    private readonly BankingService _banking;
    public AccountsPage(BankingService banking) { InitializeComponent(); _banking = banking; }
    protected override async void OnAppearing() { base.OnAppearing(); await LoadAsync(); }
    private async void OnRefreshClicked(object? sender, EventArgs e) => await LoadAsync();
    private async void OnCreateClicked(object? sender, EventArgs e) => await Shell.Current.GoToAsync(nameof(CreateAccountPage));

    private async Task LoadAsync()
    {
        try
        {
            Busy.IsVisible = Busy.IsRunning = true; ErrorLabel.Text = ""; AccountsList.Children.Clear();
            var accounts = await _banking.GetAccountsAsync() ?? [];
            foreach (var a in accounts)
            {
                AccountsList.Children.Add(new Border
                {
                    Stroke = Color.FromArgb("#D1D5DB"), BackgroundColor = Color.FromArgb("#10382A"), Padding = 16,
                    StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 18 },
                    Content = new VerticalStackLayout { Spacing = 4, Children = {
                        new Label { Text = $"{UiFormat.AccountType(a.AccountType)} Account", FontSize=18, FontAttributes=FontAttributes.Bold, TextColor = Color.FromArgb("#F8FAFC") },
                        new Label { Text = $"Account No: {a.AccountNumber}" },
                        new Label { Text = $"Status: {UiFormat.AccountStatus(a.Status)} | Currency: {a.Currency}" },
                        new Label { Text = $"Available: {a.AvailableBalance:N2} {a.Currency}", FontAttributes=FontAttributes.Bold, TextColor = Color.FromArgb("#34D399") },
                        new Label { Text = $"Account ID: {a.AccountId}", FontSize=12, TextColor = Color.FromArgb("#A7BDB2") }
                    }}
                });
            }
            if (accounts.Length == 0) AccountsList.Children.Add(new Label { Text = "No accounts found. Create your first account." });
        }
        catch (Exception ex) { ErrorLabel.Text = ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }
}

