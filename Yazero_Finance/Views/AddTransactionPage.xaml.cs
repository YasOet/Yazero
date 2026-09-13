using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class AddTransactionPage : ContentPage, IQueryAttributable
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
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("transactionId", out var value) &&
            value is Guid transactionId)
        {
            _ = viewModel.LoadTransactionAsync(transactionId);
        }
    }
}