using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class TransactionSeriesPage : ContentPage
{
    private readonly TransactionSeriesViewModel viewModel;

    public TransactionSeriesPage(
        TransactionSeriesViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;

        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadDataAsync();
    }
}