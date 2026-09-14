using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Yazero_Finance.Models;
using Yazero_Finance.Services;
using Yazero_Finance.Views;

namespace Yazero_Finance.ViewModels;

public partial class TransactionSeriesViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;

    public ObservableCollection<TransactionSeries> TransactionSeries { get; } = new();

    public TransactionSeriesViewModel(
        DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    public async Task LoadDataAsync()
    {
        var transactionSeries =
            await databaseService.GetTransactionSeriesAsync();

        TransactionSeries.Clear();

        foreach (var series in transactionSeries)
        {
            TransactionSeries.Add(series);
        }
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        await Shell.Current.GoToAsync(
            nameof(AddTransactionSeriesPage));
    }
}