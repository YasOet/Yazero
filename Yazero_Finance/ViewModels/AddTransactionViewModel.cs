using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class AddTransactionViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private Account? selectedAccount;

    [ObservableProperty]
    private TransactionType selectedTransactionType = TransactionType.Expense;

    [ObservableProperty]
    private decimal amount;

    [ObservableProperty]
    private Category? selectedCategory;

    [ObservableProperty]
    private string? note;

    [ObservableProperty]
    private DateTime date = DateTime.Today;

    public ObservableCollection<Account> Accounts { get; } = new();
    public ObservableCollection<Category> Categories { get; } = new();

    public ObservableCollection<TransactionType> TransactionTypes { get; } = new(
        Enum.GetValues<TransactionType>());

    public AddTransactionViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    public async Task LoadAccountsAsync()
    {
        var accounts = await databaseService.GetAccountsAsync();

        Accounts.Clear();

        foreach (var account in accounts.Where(account => account.IsActive))
        {
            Accounts.Add(account);
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            await Shell.Current.DisplayAlert(
                "Fehler",
                "Bitte gib einen Titel für die Transaktion ein.",
                "OK");

            return;
        }

        if (SelectedAccount is null)
        {
            await Shell.Current.DisplayAlert(
                "Fehler",
                "Bitte wähle ein Konto aus.",
                "OK");

            return;
        }

        if (Amount <= 0)
        {
            await Shell.Current.DisplayAlert(
                "Fehler",
                "Der Betrag muss größer als 0 sein.",
                "OK");

            return;
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = SelectedAccount.Id,
            Title = Title.Trim(),
            Amount = Amount,
            Type = SelectedTransactionType,
            Category = SelectedCategory?.Name,
            Note = string.IsNullOrWhiteSpace(Note)
                ? null
                : Note.Trim(),
            Date = Date
        };

        await databaseService.SaveTransactionAsync(transaction);
        await databaseService.ApplyTransactionAsync(transaction);

        await Shell.Current.GoToAsync("..");
    }

    public async Task LoadCategoriesAsync()
    {
        var categories = await databaseService.GetCategoriesAsync();

        Categories.Clear();

        foreach (var category in categories.Where(category =>
            category.Type == SelectedTransactionType))
        {
            Categories.Add(category);
        }

        SelectedCategory = Categories.FirstOrDefault();
    }
    partial void OnSelectedTransactionTypeChanged(TransactionType value)
    {
        _ = LoadCategoriesAsync();
    }
}