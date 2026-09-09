using CommunityToolkit.Mvvm.ComponentModel;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;

    [ObservableProperty]
    private string title = "Dashboard";

    [ObservableProperty]
    private decimal totalBalance = 0;

    [ObservableProperty]
    private decimal monthlyIncome = 0;

    [ObservableProperty]
    private decimal monthlyExpenses = 0;

    public DashboardViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    public async Task LoadDataAsync()
    {
        var accounts = await databaseService.GetAccountsAsync();

        TotalBalance = accounts
            .Where(account => account.IsActive)
            .Sum(account => account.Balance);
    }
}