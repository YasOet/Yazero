using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class AddTransactionSeriesPage : ContentPage
{
    private readonly AddTransactionSeriesViewModel viewModel;

    public AddTransactionSeriesPage(
        AddTransactionSeriesViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadAccountsAsync();
        await viewModel.LoadCategoriesAsync();
    }
}