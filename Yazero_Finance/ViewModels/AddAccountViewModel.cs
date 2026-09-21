using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class AddAccountViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private AccountType selectedAccountType = AccountType.Checking;

    [ObservableProperty]
    private string balanceInput = string.Empty;

    private decimal balance;

    public decimal Balance
    {
        get => balance;
        private set
        {
            if (balance == value)
                return;

            balance = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<AccountType> AccountTypes { get; } = new(
        Enum.GetValues<AccountType>());

    public AddAccountViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlertAsync(
                "Fehler",
                "Bitte gib einen Kontonamen ein.",
                "OK");

            return;
        }

        if (!decimal.TryParse(
        BalanceInput,
        NumberStyles.Number,
        CultureInfo.GetCultureInfo("de-DE"),
        out var parsedBalance))
        {
            await Shell.Current.DisplayAlertAsync(
                "Fehler",
                "Bitte gib einen gültigen Betrag ein, z. B. 1250,50.",
                "OK");

            return;
        }

        Balance = parsedBalance;

        var account = new Account
        {
            Id = Guid.NewGuid(),
            Name = Name.Trim(),
            Type = SelectedAccountType,
            Balance = Balance,
            Currency = "EUR",
            IsActive = true
        };

        await databaseService.SaveAccountAsync(account);

        await Shell.Current.GoToAsync("..");
    }
}