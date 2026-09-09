using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class AccountDetailsPage : ContentPage
{
    public AccountDetailsPage(AccountDetailsViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}