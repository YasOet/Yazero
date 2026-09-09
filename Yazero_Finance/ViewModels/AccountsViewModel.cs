using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class AccountsViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;

    public ObservableCollection<Account> Accounts { get; } = new();

    [ObservableProperty]
    private Account? selectedAccount;

    partial void OnSelectedAccountChanged(Account? value)
    {
        if (value is null)
            return;

        _ = OpenAccountAsync(value);
    }
    private async Task OpenAccountAsync(Account account)
    {
        SelectedAccount = null;

        await Shell.Current.GoToAsync(
            "AccountDetailsPage",
            new Dictionary<string, object>
            {
                ["Account"] = account
            });
    }
    public AccountsViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    public async Task LoadAccountsAsync()
    {
        var accounts = await databaseService.GetAccountsAsync();

        Accounts.Clear();

        foreach (var account in accounts)
        {
            Accounts.Add(account);
        }
    }

    [RelayCommand]
    private async Task AddAccountAsync()
    {
        await Shell.Current.GoToAsync("AddAccountPage");
    }
}