using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class AddTransactionSeriesPage : ContentPage, IQueryAttributable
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
    public void ApplyQueryAttributes(
    IDictionary<string, object> query)
    {
        if (!query.TryGetValue("id", out var idValue))
            return;

        if (Guid.TryParse(
            idValue?.ToString(),
            out var transactionSeriesId))
        {
            _ = viewModel.LoadTransactionSeriesAsync(
                transactionSeriesId);
        }
    }
}