using BankSystem.Mobile.Services;
using BankSystem.Mobile.Services.Interfaces;
using BankSystem.Mobile.ViewModels;
using BankSystem.Mobile.Views;
using Microsoft.Extensions.Logging;

namespace BankSystem.Mobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		AppDomain.CurrentDomain.UnhandledException += (_, e) => LogCrash("AppDomain.UnhandledException", e.ExceptionObject as Exception);
		TaskScheduler.UnobservedTaskException += (_, e) => { LogCrash("TaskScheduler.UnobservedTaskException", e.Exception); e.SetObserved(); };

		try
		{
			var builder = MauiApp.CreateBuilder();
			builder
				.UseMauiApp<App>()
				.ConfigureFonts(fonts =>
				{
					fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
					fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				});

			builder.Services.AddSingleton<ITokenStore, TokenStore>();
			builder.Services.AddSingleton<ApiClient>(sp =>
			{
				var http = new HttpClient { BaseAddress = new Uri(ApiConfig.BaseUrl) };
				return new ApiClient(http, sp.GetRequiredService<ITokenStore>());
			});
			builder.Services.AddSingleton<AuthService>();
			builder.Services.AddSingleton<BankingService>();

			builder.Services.AddTransient<LoginViewModel>();
			builder.Services.AddTransient<DashboardViewModel>();

			builder.Services.AddTransient<SplashPage>();
			builder.Services.AddTransient<WelcomePage>();
			builder.Services.AddTransient<LoginPage>();
			builder.Services.AddTransient<RegisterPage>();
			builder.Services.AddTransient<ForgotPasswordPage>();
			builder.Services.AddTransient<ResetPasswordPage>();
			builder.Services.AddTransient<DashboardPage>();
			builder.Services.AddTransient<AccountsPage>();
			builder.Services.AddTransient<CreateAccountPage>();
			builder.Services.AddTransient<TransferPage>();
			builder.Services.AddTransient<DepositPage>();
			builder.Services.AddTransient<WithdrawPage>();
			builder.Services.AddTransient<TransactionsPage>();
			builder.Services.AddTransient<TransactionDetailsPage>();
			builder.Services.AddTransient<BeneficiariesPage>();
			builder.Services.AddTransient<KycPage>();
			builder.Services.AddTransient<ProfilePage>();
			builder.Services.AddTransient<NotificationsPage>();
			builder.Services.AddTransient<SecuritySettingsPage>();
			builder.Services.AddTransient<ChangePasswordPage>();
			builder.Services.AddTransient<SupportPage>();

#if DEBUG
			builder.Logging.AddDebug();
#endif

			var app = builder.Build();
			LogInfo($"MauiApp built. BaseUrl={ApiConfig.BaseUrl}");
			return app;
		}
		catch (Exception ex)
		{
			LogCrash("MauiProgram.CreateMauiApp", ex);
			throw;
		}
	}

	private static void LogCrash(string source, Exception? ex)
	{
		try
		{
			var path = Path.Combine(FileSystem.AppDataDirectory, "startup-crash.log");
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			File.AppendAllText(path, $"[{DateTime.Now:O}] {source}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
		}
		catch
		{
			try
			{
				var fallback = Path.Combine(Path.GetTempPath(), "BankSystem.Mobile.startup-crash.log");
				File.AppendAllText(fallback, $"[{DateTime.Now:O}] {source}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
			}
			catch { }
		}
	}

	private static void LogInfo(string message)
	{
		try
		{
			var path = Path.Combine(FileSystem.AppDataDirectory, "startup.log");
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			File.AppendAllText(path, $"[{DateTime.Now:O}] {message}{Environment.NewLine}");
		}
		catch { }
	}
}
