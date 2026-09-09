using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class AddAccountPage : ContentPage
{
    public AddAccountPage(AddAccountViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}