using Yazero_Finance.Views;

namespace Yazero_Finance;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            nameof(AddAccountPage),
            typeof(Views.AddAccountPage));

        Routing.RegisterRoute(
            nameof(AccountDetailsPage),
            typeof(Views.AccountDetailsPage));

        Routing.RegisterRoute(
            nameof(AddTransactionPage),
            typeof(Views.AddTransactionPage));

        Routing.RegisterRoute(
            nameof(CategoriesPage),
            typeof(Views.CategoriesPage));

        Routing.RegisterRoute(
            nameof(AddTransactionSeriesPage),
            typeof(AddTransactionSeriesPage));
    }
}