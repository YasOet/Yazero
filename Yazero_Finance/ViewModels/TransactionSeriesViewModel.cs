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

    [ObservableProperty]
    private TransactionSeries? selectedTransactionSeries;

    public TransactionSeriesViewModel(
        DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }

    public async Task LoadDataAsync()
    {
        var transactionSeries =
            await databaseService.GetTransactionSeriesAsync();

        var accounts =
            await databaseService.GetAccountsAsync();

        TransactionSeries.Clear();

        foreach (var series in transactionSeries)
        {
            series.AccountName = accounts
                .FirstOrDefault(account =>
                    account.Id == series.AccountId)?
                .Name ?? "Unbekannt";

            TransactionSeries.Add(series);
        }
    }

    partial void OnSelectedTransactionSeriesChanged(
    TransactionSeries? value)
    {
        if (value is null)
            return;

        _ = OpenTransactionSeriesAsync(value);

        SelectedTransactionSeries = null;
    }

    private async Task OpenTransactionSeriesAsync(
    TransactionSeries transactionSeries)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(AddTransactionSeriesPage)}?id={transactionSeries.Id}");
    }

    [RelayCommand]
    private async Task AddAsync()
    {
        await Shell.Current.GoToAsync(
            nameof(AddTransactionSeriesPage));
    }
}