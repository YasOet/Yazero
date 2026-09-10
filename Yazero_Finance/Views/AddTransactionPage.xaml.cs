using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class AddTransactionPage : ContentPage
{
    private readonly AddTransactionViewModel viewModel;

    public AddTransactionPage(AddTransactionViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadAccountsAsync();

        if (viewModel.SelectedTransactionType == Models.TransactionType.Expense)
        {
            await viewModel.LoadCategoriesAsync();
        }
    }
}