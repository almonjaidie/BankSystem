using System.Collections.ObjectModel;
using System.Windows.Input;
using BankSystem.Mobile.Models;
using BankSystem.Mobile.Services;

namespace BankSystem.Mobile.ViewModels;

public sealed class DashboardViewModel(BankingService banking) : BaseViewModel
{
    public ObservableCollection<AccountResponse> Accounts { get; } = new();
    public ICommand LoadCommand => new Command(async () => await LoadAsync());
    public ICommand CreateAccountCommand => new Command(async () => await CreateAsync());

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true; Error = null;
        try
        {
            Accounts.Clear();
            var items = await banking.GetAccountsAsync() ?? [];
            foreach (var a in items) Accounts.Add(a);
        }
        catch (Exception ex) { Error = ex.Message; }
        finally { IsBusy = false; }
    }

    private async Task CreateAsync()
    {
        try { await banking.CreateAccountAsync(1, "USD"); await LoadAsync(); }
        catch (Exception ex) { Error = ex.Message; }
    }
}
