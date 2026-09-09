using CommunityToolkit.Mvvm.ComponentModel;

namespace Yazero_Finance.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    [ObservableProperty]
    private string title = "Dashboard";

    [ObservableProperty]
    private decimal totalBalance = 0;

    [ObservableProperty]
    private decimal monthlyIncome = 0;

    [ObservableProperty]
    private decimal monthlyExpenses = 0;
}