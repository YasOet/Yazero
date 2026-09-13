using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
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
    private decimal balance;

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