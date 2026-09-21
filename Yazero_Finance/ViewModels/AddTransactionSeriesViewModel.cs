using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class AddTransactionSeriesViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;

    private Guid? editingTransactionSeriesId; 
    private TransactionSeries? editingTransactionSeries;

    [ObservableProperty]
    private bool isActive = true;
    [ObservableProperty]
    private bool isEditing;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private Account? selectedAccount;

    [ObservableProperty]
    private TransactionType selectedTransactionType =
        TransactionType.Expense;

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
    private DateTime startDate = DateTime.Today;

    [ObservableProperty]
    private bool hasEndDate;

    [ObservableProperty]
    private DateTime? endDate;

    [ObservableProperty]
    private TransactionSeriesInterval selectedInterval =
        TransactionSeriesInterval.Monthly;

    public ObservableCollection<Account> Accounts { get; } = new();

    public ObservableCollection<Category> Categories { get; } = new();

    public ObservableCollection<TransactionType> TransactionTypes { get; } =
        new(Enum.GetValues<TransactionType>());

    public ObservableCollection<TransactionSeriesInterval> Intervals { get; } =
        new(Enum.GetValues<TransactionSeriesInterval>());

    public AddTransactionSeriesViewModel(
        DatabaseService databaseService)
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

    public async Task LoadTransactionSeriesAsync(Guid transactionSeriesId)
    {
        await LoadAccountsAsync();

        var transactionSeries =
            await databaseService.GetTransactionSeriesAsync(
                transactionSeriesId);

        if (transactionSeries is null)
            return;

        editingTransactionSeries = transactionSeries;
        editingTransactionSeriesId = transactionSeries.Id;

        IsEditing = true;
        IsActive = transactionSeries.IsActive;

        Title = transactionSeries.Title;

        Amount = transactionSeries.Amount;
        AmountInput = transactionSeries.Amount.ToString(
            "0.00",
            CultureInfo.GetCultureInfo("de-DE"));

        SelectedTransactionType = transactionSeries.Type;
        StartDate = transactionSeries.StartDate;

        HasEndDate = transactionSeries.EndDate is not null;
        EndDate = transactionSeries.EndDate;

        SelectedInterval = transactionSeries.Interval;

        Note = transactionSeries.Note;

        SelectedAccount = Accounts
            .FirstOrDefault(account =>
                account.Id == transactionSeries.AccountId);

        await LoadCategoriesAsync();

        SelectedCategory = Categories
            .FirstOrDefault(category =>
                category.Name == transactionSeries.Category);
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            await Shell.Current.DisplayAlertAsync(
                "Fehler",
                "Bitte gib einen Titel für die Transaktionsserie ein.",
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

        if (HasEndDate && EndDate is not null &&
            EndDate.Value.Date < StartDate.Date)
        {
            await Shell.Current.DisplayAlertAsync(
                "Fehler",
                "Das Enddatum darf nicht vor dem Startdatum liegen.",
                "OK");

            return;
        }

        var transactionSeries = new TransactionSeries
        {
            Id = editingTransactionSeriesId ?? Guid.NewGuid(),

            Title = Title.Trim(),

            AccountId = SelectedAccount.Id,

            Amount = Amount,

            Type = SelectedTransactionType,

            Category = SelectedCategory?.Name,

            Note = string.IsNullOrWhiteSpace(Note)
                ? null
                : Note.Trim(),

            StartDate = StartDate,

            EndDate = HasEndDate
                ? EndDate
                : null,

            Interval = SelectedInterval,

            LastGeneratedDate = editingTransactionSeries?.LastGeneratedDate,

            IsActive = IsActive
        };

        await databaseService.SaveTransactionSeriesAsync(
            transactionSeries);

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (editingTransactionSeries is null)
            return;

        var shouldDelete = await Shell.Current.DisplayAlertAsync(
            "Transaktionsserie löschen",
            $"Möchtest du die Transaktionsserie „{editingTransactionSeries.Title}“ wirklich löschen?\n\n" +
            "Bereits erzeugte Transaktionen bleiben erhalten.",
            "Löschen",
            "Abbrechen");

        if (!shouldDelete)
            return;

        await databaseService.DeleteTransactionSeriesAsync(
            editingTransactionSeries);

        await Shell.Current.GoToAsync("..");
    }

    partial void OnSelectedTransactionTypeChanged(
        TransactionType value)
    {
        _ = LoadCategoriesAsync();
    }
}