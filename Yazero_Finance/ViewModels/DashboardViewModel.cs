using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;
using Yazero_Finance.Models;
using Yazero_Finance.Services;

namespace Yazero_Finance.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly DatabaseService databaseService;

    [ObservableProperty]
    private string title = "Dashboard";

    [ObservableProperty]
    private decimal totalBalance = 0;

    [ObservableProperty]
    private decimal monthlyIncome = 0;

    [ObservableProperty]
    private decimal monthlyExpenses = 0;

    [ObservableProperty]
    private DashboardTimeRange selectedTimeRange = DashboardTimeRange.OneMonth;
    public ObservableCollection<DashboardTimeRange> TimeRanges { get; } = new(
    Enum.GetValues<DashboardTimeRange>());

    public Dictionary<DateTime, decimal> ExpenseChartData { get; private set; } = new();

    public ISeries[] ExpenseSeries { get; private set; } = Array.Empty<ISeries>();
    public Axis[] ExpenseYAxes { get; } =
    [
        new Axis
        {
            Labeler = value => $"{value:N0} €"
        }
    ];
    public Axis[] ExpenseXAxes { get; private set; } =
    [
        new Axis
        {
            Labels = Array.Empty<string>()
        }
    ];

    public ObservableCollection<Transaction> RecentTransactions { get; } = new();

    public DashboardViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }
    public async Task LoadDataAsync()
    {
        var accounts = await databaseService.GetAccountsAsync();
        var transactions = await databaseService.GetTransactionsAsync();

        TotalBalance = accounts
        .Where(account => account.IsActive)
        .Sum(account => account.Balance);

        var currentMonth = DateTime.Today;

        MonthlyIncome = transactions
            .Where(transaction =>
                transaction.Type == TransactionType.Income &&
                transaction.Date.Year == currentMonth.Year &&
                transaction.Date.Month == currentMonth.Month)
            .Sum(transaction => transaction.Amount);

        MonthlyExpenses = transactions
            .Where(transaction =>
                transaction.Type == TransactionType.Expense &&
                transaction.Date.Year == currentMonth.Year &&
                transaction.Date.Month == currentMonth.Month)
            .Sum(transaction => transaction.Amount);

        var expenses = GetExpensesForSelectedRange(transactions);
        var income = GetIncomeForSelectedRange(transactions);

        ExpenseChartData = GroupExpensesByPeriod(expenses);

        var incomeChartData = GroupExpensesByPeriod(income);

        var chartPeriods = GetChartPeriods(ExpenseChartData, incomeChartData);

        ExpenseSeries =
        [
            new LineSeries<decimal>
            {
                Values = chartPeriods
                    .Select(period =>
                        ExpenseChartData.TryGetValue(
                            period,
                            out var expense)
                                ? expense
                                : 0)
                    .ToArray(),

                Name = "Ausgaben"
            },

            new LineSeries<decimal>
            {
                Values = chartPeriods
                    .Select(period =>
                        incomeChartData.TryGetValue(
                            period,
                            out var incomeValue)
                                ? incomeValue
                                : 0)
                    .ToArray(),

                Name = "Einnahmen"
            }
        ];

        ExpenseXAxes =
        [
            new Axis
            {
                Labels = chartPeriods
                    .Select(date => SelectedTimeRange switch
                    {
                        DashboardTimeRange.OneWeek => date.ToString("dd.MM"),
                        DashboardTimeRange.OneMonth => date.ToString("dd.MM"),
                        DashboardTimeRange.ThreeMonths => date.ToString("dd.MM"),
                        DashboardTimeRange.TwelveMonths => date.ToString("MMM yy"),
                        _ => date.ToString("dd.MM")
                    })
                    .ToArray()
            }
        ];

        OnPropertyChanged(nameof(ExpenseChartData));
        OnPropertyChanged(nameof(ExpenseSeries));
        OnPropertyChanged(nameof(ExpenseXAxes));

        RecentTransactions.Clear();

        foreach (var transaction in transactions.Take(5))
        {
            transaction.AccountName = accounts
                .FirstOrDefault(account => account.Id == transaction.AccountId)?
                .Name ?? "Unbekannt";

            RecentTransactions.Add(transaction);
        }
    }
    private DateTime GetStartDate()
    {
        var today = DateTime.Today;

        return SelectedTimeRange switch
        {
            DashboardTimeRange.OneWeek => today.AddDays(-6),
            DashboardTimeRange.OneMonth => today.AddMonths(-1).AddDays(1),
            DashboardTimeRange.ThreeMonths => today.AddMonths(-3).AddDays(1),
            DashboardTimeRange.TwelveMonths => today.AddMonths(-12).AddDays(1),
            _ => today.AddMonths(-1).AddDays(1)
        };
    }
    partial void OnSelectedTimeRangeChanged(DashboardTimeRange value)
    {
        _ = UpdateExpenseChartAsync();
    }

    private async Task UpdateExpenseChartAsync()
    {
        var transactions = await databaseService.GetTransactionsAsync();

        var expenses = GetExpensesForSelectedRange(transactions);
        var income = GetIncomeForSelectedRange(transactions);

        ExpenseChartData = GroupExpensesByPeriod(expenses);

        var incomeChartData = GroupExpensesByPeriod(income);

        var chartPeriods = GetChartPeriods(
            ExpenseChartData,
            incomeChartData);

        ExpenseSeries =
        [
            new LineSeries<decimal>
        {
            Values = chartPeriods
                .Select(period =>
                    ExpenseChartData.TryGetValue(
                        period,
                        out var expense)
                            ? expense
                            : 0)
                .ToArray(),

            Name = "Ausgaben"
        },

        new LineSeries<decimal>
        {
            Values = chartPeriods
                .Select(period =>
                    incomeChartData.TryGetValue(
                        period,
                        out var incomeValue)
                            ? incomeValue
                            : 0)
                .ToArray(),

            Name = "Einnahmen"
        }
        ];

        ExpenseXAxes =
        [
            new Axis
        {
            Labels = chartPeriods
                .Select(date => SelectedTimeRange switch
                {
                    DashboardTimeRange.OneWeek => date.ToString("dd.MM"),
                    DashboardTimeRange.OneMonth => date.ToString("dd.MM"),
                    DashboardTimeRange.ThreeMonths => date.ToString("dd.MM"),
                    DashboardTimeRange.TwelveMonths => date.ToString("MMM yy"),
                    _ => date.ToString("dd.MM")
                })
                .ToArray()
        }
        ];

        OnPropertyChanged(nameof(ExpenseChartData));
        OnPropertyChanged(nameof(ExpenseSeries));
        OnPropertyChanged(nameof(ExpenseXAxes));
    }

    private List<Transaction> GetExpensesForSelectedRange(
    List<Transaction> transactions)
    {
        var startDate = GetStartDate();
        var endDate = DateTime.Today;

        return transactions
            .Where(transaction =>
                transaction.Type == TransactionType.Expense &&
                transaction.Date.Date >= startDate.Date &&
                transaction.Date.Date <= endDate.Date)
            .OrderBy(transaction => transaction.Date)
            .ToList();
    }

    private Dictionary<DateTime, decimal> GroupExpensesByPeriod(
    List<Transaction> expenses)
    {
        var groupedExpenses = new Dictionary<DateTime, decimal>();

        foreach (var expense in expenses)
        {
            DateTime periodStart;

            switch (SelectedTimeRange)
            {
                case DashboardTimeRange.OneWeek:
                case DashboardTimeRange.OneMonth:
                    periodStart = expense.Date.Date;
                    break;

                case DashboardTimeRange.ThreeMonths:
                    var daysSinceMonday =
                        ((int)expense.Date.DayOfWeek + 6) % 7;

                    periodStart = expense.Date.Date.AddDays(-daysSinceMonday);
                    break;

                case DashboardTimeRange.TwelveMonths:
                    periodStart = new DateTime(
                        expense.Date.Year,
                        expense.Date.Month,
                        1);
                    break;

                default:
                    periodStart = expense.Date.Date;
                    break;
            }

            if (groupedExpenses.ContainsKey(periodStart))
            {
                groupedExpenses[periodStart] += expense.Amount;
            }
            else
            {
                groupedExpenses[periodStart] = expense.Amount;
            }
        }

        return groupedExpenses
            .OrderBy(entry => entry.Key)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value);
    }

    private List<DateTime> GetChartPeriods(
    Dictionary<DateTime, decimal> expenses,
    Dictionary<DateTime, decimal> income)
    {
        return expenses.Keys
            .Concat(income.Keys)
            .Distinct()
            .OrderBy(date => date)
            .ToList();
    }

    private List<Transaction> GetIncomeForSelectedRange(
    List<Transaction> transactions)
    {
        var startDate = GetStartDate();
        var endDate = DateTime.Today;

        return transactions
            .Where(transaction =>
                transaction.Type == TransactionType.Income &&
                transaction.Date.Date >= startDate.Date &&
                transaction.Date.Date <= endDate.Date)
            .OrderBy(transaction => transaction.Date)
            .ToList();
    }
}