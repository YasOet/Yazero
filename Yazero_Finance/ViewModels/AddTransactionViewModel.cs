using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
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
    private string amountInput = string.Empty;

    private decimal amount;

    public decimal Amount
    {
        get => amount;
        private set
        {
            if (amount == value)
                return;

            amount = value;
            OnPropertyChanged();
        }
    }

    [ObservableProperty]
    private Category? selectedCategory;

    [ObservableProperty]
    private string? note;

    [ObservableProperty]
    private DateTime date = DateTime.Today;

    public ObservableCollection<Account> Accounts { get; } = new();
    public ObservableCollection<Category> Categories { get; } = new();

    private Guid? editingTransactionId;

    public bool IsEditing => editingTransactionId.HasValue;

    public string PageTitle =>
    IsEditing
        ? "Transaktion bearbeiten"
        : "Transaktion hinzufügen";

    public string SaveButtonText =>
    IsEditing
        ? "Änderungen speichern"
        : "Transaktion hinzufügen";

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
            await Shell.Current.DisplayAlertAsync(
                "Fehler",
                "Bitte gib einen Titel für die Transaktion ein.",
                "OK");

            return;
        }

        if (SelectedAccount is null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Fehler",
                "Bitte wähle ein Konto aus.",
                "OK");

            return;
        }

        if (!decimal.TryParse(
            AmountInput,
            NumberStyles.Number,
            CultureInfo.GetCultureInfo("de-DE"),
            out var parsedAmount) ||
            parsedAmount <= 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Fehler",
                "Bitte gib einen gültigen Betrag ein, z. B. 12,50.",
                "OK");

            return;
        }

        Amount = parsedAmount;

        if (SelectedCategory is null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Fehler",
                "Bitte wähle eine Kategorie aus.",
                "OK");

            return;
        }

        if (editingTransactionId.HasValue)
        {
            var existingTransaction = await databaseService
                .GetTransactionAsync(editingTransactionId.Value);

            if (existingTransaction is null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Fehler",
                    "Die zu bearbeitende Transaktion wurde nicht gefunden.",
                    "OK");

                return;
            }

            await databaseService.RevertTransactionAsync(existingTransaction);

            existingTransaction.AccountId = SelectedAccount.Id;
            existingTransaction.Title = Title.Trim();
            existingTransaction.Amount = Amount;
            existingTransaction.Type = SelectedTransactionType;
            existingTransaction.Category = SelectedCategory.Name;
            existingTransaction.Note = string.IsNullOrWhiteSpace(Note)
                ? null
                : Note.Trim();
            existingTransaction.Date = Date;

            await databaseService.SaveTransactionAsync(existingTransaction);
            await databaseService.ApplyTransactionAsync(existingTransaction);
        }
        else
        {
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountId = SelectedAccount.Id,
                Title = Title.Trim(),
                Amount = Amount,
                Type = SelectedTransactionType,
                Category = SelectedCategory.Name,
                Note = string.IsNullOrWhiteSpace(Note)
                    ? null
                    : Note.Trim(),
                Date = Date
            };

            await databaseService.SaveTransactionAsync(transaction);
            await databaseService.ApplyTransactionAsync(transaction);
        }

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
    public async Task LoadTransactionAsync(Guid transactionId)
    {
        await LoadAccountsAsync();

        var transaction = await databaseService.GetTransactionAsync(transactionId);

        if (transaction is null)
            return;

        editingTransactionId = transaction.Id;

        OnPropertyChanged(nameof(IsEditing));
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(SaveButtonText));

        Title = transaction.Title;

        Amount = transaction.Amount;

        AmountInput = transaction.Amount.ToString(
            "0.00",
            CultureInfo.GetCultureInfo("de-DE"));

        SelectedTransactionType = transaction.Type;
        Note = transaction.Note;
        Date = transaction.Date;

        SelectedAccount = Accounts
            .FirstOrDefault(account => account.Id == transaction.AccountId);

        await LoadCategoriesAsync();

        SelectedCategory = Categories
            .FirstOrDefault(category =>
                category.Name == transaction.Category);
    }
    partial void OnSelectedTransactionTypeChanged(TransactionType value)
    {
        _ = LoadCategoriesAsync();
    }
}