using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class KycPage : ContentPage
{
    private readonly BankingService _banking;
    private string? _sessionUrl;
    public KycPage(BankingService banking) { InitializeComponent(); _banking = banking; }
    protected override async void OnAppearing() { base.OnAppearing(); await LoadAsync(); }
    private async void OnRefreshClicked(object? sender, EventArgs e) => await LoadAsync();
    private async Task LoadAsync()
    {
        try { Busy.IsVisible = Busy.IsRunning = true; ErrorLabel.Text = ""; var s = await _banking.GetKycStatusAsync(); StatusLabel.Text = UiFormat.KycStatus(s?.Status ?? 1); DetailLabel.Text = $"Last decision: {s?.DecidedAtUtc?.ToLocalTime().ToString("g") ?? "N/A"}"; }
        catch (Exception ex) { ErrorLabel.Text = ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }
    private async void OnStartClicked(object? sender, EventArgs e)
    {
        try
        {
            Busy.IsVisible = Busy.IsRunning = true; ErrorLabel.Text = "";
            var r = await _banking.CreateKycSessionAsync();
            StatusLabel.Text = UiFormat.KycStatus(r?.Status ?? 2);
            _sessionUrl = r?.SessionUrl;
            UrlLabel.Text = string.IsNullOrWhiteSpace(_sessionUrl) ? "Session created. No URL returned by backend/Didit config." : $"Open verification: {_sessionUrl}";
            if (!string.IsNullOrWhiteSpace(_sessionUrl)) await Launcher.Default.OpenAsync(_sessionUrl);
        }
        catch (Exception ex) { ErrorLabel.Text = ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }
}
