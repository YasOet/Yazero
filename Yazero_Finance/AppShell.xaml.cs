namespace Yazero_Finance;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            "AddAccountPage",
            typeof(Views.AddAccountPage));

        Routing.RegisterRoute(
            "AccountDetailsPage",
            typeof(Views.AccountDetailsPage));

        Routing.RegisterRoute(
            "AddTransactionPage",
            typeof(Views.AddTransactionPage));

        Routing.RegisterRoute(
            "CategoriesPage",
            typeof(Views.CategoriesPage));
    }
}