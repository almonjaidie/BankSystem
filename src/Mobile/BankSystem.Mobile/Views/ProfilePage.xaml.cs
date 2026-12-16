using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.Views;

public partial class ProfilePage : ContentPage
{
    private readonly BankingService _banking;
    public ProfilePage(BankingService banking) { InitializeComponent(); _banking = banking; }
    protected override async void OnAppearing() { base.OnAppearing(); await LoadAsync(); }
    private async void OnRefreshClicked(object? sender, EventArgs e) => await LoadAsync();
    private async Task LoadAsync()
    {
        try { Busy.IsVisible = Busy.IsRunning = true; MessageLabel.Text=""; var p = await _banking.GetProfileAsync(); if (p==null) return;
            FirstName.Text=p.FirstName; LastName.Text=p.LastName; SummaryLabel.Text=$"{p.Email} | {p.CustomerNumber} | KYC: {UiFormat.KycStatus(p.KycStatus)}"; }
        catch (Exception ex) { MessageLabel.TextColor=Colors.Red; MessageLabel.Text=ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }
    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        try { Busy.IsVisible = Busy.IsRunning = true; MessageLabel.Text=""; var p = await _banking.UpdateProfileAsync(new UpdateCustomerProfileRequest(FirstName.Text??"", LastName.Text??"", Phone.Text, Address.Text, City.Text, Country.Text));
            MessageLabel.TextColor = Color.FromArgb("#34D399"); MessageLabel.Text = "Profile updated."; SummaryLabel.Text=$"{p?.Email} | {p?.CustomerNumber} | KYC: {UiFormat.KycStatus(p?.KycStatus ?? 1)}"; }
        catch (Exception ex) { MessageLabel.TextColor=Colors.Red; MessageLabel.Text=ex.Message; }
        finally { Busy.IsVisible = Busy.IsRunning = false; }
    }
}

