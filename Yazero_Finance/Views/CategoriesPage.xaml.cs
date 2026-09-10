using Yazero_Finance.ViewModels;

namespace Yazero_Finance.Views;

public partial class CategoriesPage : ContentPage
{
    private readonly CategoriesViewModel viewModel;

    public CategoriesPage(CategoriesViewModel viewModel)
    {
        InitializeComponent();

        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await viewModel.LoadCategoriesAsync();
    }
}