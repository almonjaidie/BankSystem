using BankSystem.Mobile.Services;
using BankSystem.Mobile.Services.Interfaces;
using BankSystem.Mobile.Views;
using Microsoft.Extensions.DependencyInjection;

namespace BankSystem.Mobile;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(CreateAccountPage), typeof(CreateAccountPage));
		Routing.RegisterRoute(nameof(DepositPage), typeof(DepositPage));
		Routing.RegisterRoute(nameof(WithdrawPage), typeof(WithdrawPage));
		Routing.RegisterRoute(nameof(TransactionDetailsPage), typeof(TransactionDetailsPage));
		Routing.RegisterRoute(nameof(BeneficiariesPage), typeof(BeneficiariesPage));
		Routing.RegisterRoute(nameof(ChangePasswordPage), typeof(ChangePasswordPage));
	}

	private async void OnLogoutClicked(object? sender, EventArgs e)
	{
		var store = Application.Current?.Handler?.MauiContext?.Services.GetService<ITokenStore>();
		if (store != null) await store.ClearAsync();
		await GoToAsync("//WelcomePage");
	}
}
