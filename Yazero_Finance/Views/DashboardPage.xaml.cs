using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}