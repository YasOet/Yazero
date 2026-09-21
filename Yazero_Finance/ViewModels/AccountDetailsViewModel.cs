using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class AccountDetailsViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService databaseService;

    [ObservableProperty]
    private Account? account;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private AccountType selectedAccountType;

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

    public AccountDetailsViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("Account", out var value))
            return;

        if (value is not Account selectedAccount)
            return;

        Account = selectedAccount;

        Name = selectedAccount.Name;
        SelectedAccountType = selectedAccount.Type;
        Balance = selectedAccount.Balance;

        BalanceInput = selectedAccount.Balance.ToString(
            "0.00",
            CultureInfo.GetCultureInfo("de-DE"));
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (Account is null)
            return;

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

        Account.Name = Name.Trim();
        Account.Type = SelectedAccountType;
        Account.Balance = Balance;

        await databaseService.SaveAccountAsync(Account);

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Account is null)
            return;

        bool confirmed = await Shell.Current.DisplayAlertAsync(
            "Konto löschen",
            $"Möchtest du das Konto „{Account.Name}“ wirklich löschen?",
            "Löschen",
            "Abbrechen");

        if (!confirmed)
            return;

        await databaseService.DeleteAccountAsync(Account);

        await Shell.Current.GoToAsync("..");
    }
}