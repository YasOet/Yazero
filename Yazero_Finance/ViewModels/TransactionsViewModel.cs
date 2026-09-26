using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class TransactionsViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;
    public Account AllAccountsOption { get; } = new()
    {
        Id = Guid.Empty,
        Name = "Alle Konten"
    };
    public ObservableCollection<Transaction> Transactions { get; } = new();

    public ObservableCollection<Account> Accounts { get; } = new(); 
    
    private List<Transaction> allTransactions = new();

    [ObservableProperty]
    private Account? selectedAccount;

    partial void OnSelectedAccountChanged(Account? value)
    {
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        Transactions.Clear();

        var filteredTransactions = SelectedAccount is null ||
                           SelectedAccount.Id == Guid.Empty
                           ? allTransactions
                           : allTransactions.Where(transaction =>
                                transaction.AccountId == SelectedAccount.Id);

        foreach (var transaction in filteredTransactions)
        {
            Transactions.Add(transaction);
        }
    }
    public TransactionsViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }
    public async Task LoadTransactionsAsync()
    {
        allTransactions = await databaseService.GetTransactionsAsync();
        var accounts = await databaseService.GetAccountsAsync();

        Transactions.Clear();

        foreach (var transaction in allTransactions)
        {
            transaction.AccountName = accounts
                .FirstOrDefault(account => account.Id == transaction.AccountId)?
                .Name ?? "Unbekannt";

            Transactions.Add(transaction);
        }

        Accounts.Clear();

        Accounts.Add(AllAccountsOption);

        foreach (var account in accounts)
        {
            Accounts.Add(account);
        }
        SelectedAccount = Accounts.FirstOrDefault();
    }

    public string GetAccountName(Guid accountId)
    {
        return Accounts
            .FirstOrDefault(account => account.Id == accountId)?
            .Name ?? "Unbekannt";
    }

    [RelayCommand]
    private async Task AddTransactionAsync()
    {
        await Shell.Current.GoToAsync("AddTransactionPage");
    }

    [RelayCommand]
    private async Task ManageCategoriesAsync()
    {
        await Shell.Current.GoToAsync("CategoriesPage");
    }
    [RelayCommand]
    private async Task DeleteTransactionAsync(Transaction transaction)
    {
        var shouldDelete = await Shell.Current.DisplayAlertAsync(
            "Transaktion löschen",
            $"Möchtest du „{transaction.Title}“ wirklich löschen?",
            "Löschen",
            "Abbrechen");

        if (!shouldDelete)
            return;

        await databaseService.RevertTransactionAsync(transaction);

        await databaseService.DeleteTransactionAsync(transaction);

        await LoadTransactionsAsync();
    }
    [RelayCommand]
    private async Task EditTransactionAsync(Transaction transaction)
    {
        await Shell.Current.GoToAsync(
            "AddTransactionPage",
            new Dictionary<string, object>
            {
                ["transactionId"] = transaction.Id
            });
    }
}