using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.Kernel.Sketches;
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

    public ObservableCollection<Account> Accounts { get; } = new();

    [ObservableProperty]
    private Account? selectedAccount;

    public ObservableCollection<AccountChartPoint> AccountChartPoints { get; } = new();

    public ObservableCollection<ISeries> AccountSeries { get; } = new();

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

    public ICartesianAxis[] AccountXAxes { get; private set; } = [];
    public Axis[] AccountYAxes { get; } =
[
    new Axis
    {
        Labeler = value => $"{value:N0} €"
    }
];

    public ObservableCollection<Transaction> RecentTransactions { get; } = new();

    public ObservableCollection<Transaction> UpcomingTransactions { get; } = new();

    [ObservableProperty]
    private bool showFutureSeries = true;

    [ObservableProperty]
    private int futureDays = 7;

    public ObservableCollection<int> FutureDayOptions { get; } =
    new()
    {
        7,
        14,
        30,
        60,
        90
    };
    public DashboardViewModel(DatabaseService databaseService)
    {
        this.databaseService = databaseService;
    }
    public async Task LoadDataAsync()
    {
        await databaseService.GenerateDueTransactionSeriesAsync();
        var accounts = await databaseService.GetAccountsAsync();

        Accounts.Clear();

        Accounts.Add(new Account
        {
            Id = Guid.Empty,
            Name = "Alle Konten"
        });

        foreach (var account in accounts.Where(account => account.IsActive))
        {
            Accounts.Add(account);
        }

        if (SelectedAccount is null)
        {
            SelectedAccount = Accounts.FirstOrDefault();
        }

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

        await LoadAccountChartDataAsync();
        await LoadUpcomingTransactionsAsync();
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
        _ = LoadAccountChartDataAsync();
    }
    partial void OnSelectedAccountChanged(Account? value)
    {
        _ = LoadAccountChartDataAsync();
    }
    partial void OnFutureDaysChanged(int value)
    {
        _ = LoadAccountChartDataAsync();
    }
    partial void OnShowFutureSeriesChanged(bool value)
    {
        _ = LoadAccountChartDataAsync();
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

    private async Task LoadAccountChartDataAsync()
    {
        AccountChartPoints.Clear();

        var accounts =
            await databaseService.GetAccountsAsync();

        var activeAccounts = accounts
            .Where(account => account.IsActive)
            .ToList();

        if (SelectedAccount is not null &&
            SelectedAccount.Id != Guid.Empty)
        {
            activeAccounts = activeAccounts
                .Where(account =>
                    account.Id == SelectedAccount.Id)
                .ToList();
        }

        foreach (var account in activeAccounts)
        {

            var historicalPoints =
                await databaseService.GetAccountChartPointsAsync(
                    account.Id);

            var startDate = GetStartDate();
            var endDate = DateTime.Today;

            var startPoint = historicalPoints
                .Where(point => point.Date.Date <= startDate.Date)
                .OrderByDescending(point => point.Date)
                .FirstOrDefault();

            var rangePoints = historicalPoints
                .Where(point =>
                    point.Date.Date >= startDate.Date &&
                    point.Date.Date <= endDate.Date)
                .ToList();

            if (startPoint is not null &&
                !rangePoints.Any(point =>
                    point.Date.Date == startDate.Date))
            {
                startPoint = new AccountChartPoint
                {
                    Date = startDate,
                    AccountId = startPoint.AccountId,
                    AccountName = startPoint.AccountName,
                    Capital = startPoint.Capital,
                    Belastung = 0,
                    Einnahme = 0,
                    IsProjected = false
                };

                rangePoints.Insert(0, startPoint);
            }

            var points = rangePoints;

            if (ShowFutureSeries)
            {
                var projectionStartDate =
                    DateTime.Today.AddDays(1);

                var projectionEndDate =
                    DateTime.Today.AddDays(FutureDays);

                var projectedTransactions =
                    await databaseService.GetProjectedTransactionsAsync(
                        account.Id,
                        projectionStartDate,
                        projectionEndDate);

                decimal projectedCapital = account.Balance;

                var projectedDailyTransactions =
                    projectedTransactions
                        .GroupBy(transaction => transaction.Date.Date)
                        .OrderBy(group => group.Key);

                foreach (var day in projectedDailyTransactions)
                {
                    decimal dailyIncome = day
                        .Where(transaction =>
                            transaction.Type == TransactionType.Income)
                        .Sum(transaction => transaction.Amount);

                    decimal dailyExpenses = day
                        .Where(transaction =>
                            transaction.Type == TransactionType.Expense)
                        .Sum(transaction => transaction.Amount);

                    projectedCapital += dailyIncome;
                    projectedCapital -= dailyExpenses;

                    points.Add(
                        new AccountChartPoint
                        {
                            Date = day.Key,
                            AccountId = account.Id,
                            AccountName = account.Name,
                            Capital = projectedCapital,
                            Belastung = dailyExpenses,
                            Einnahme = dailyIncome,
                            IsProjected = true
                        });
                }

                System.Diagnostics.Debug.WriteLine(
                    $"Prognose: {points.Count(point => point.IsProjected)} Punkte für {account.Name}");
            }

            foreach (var point in points
                .OrderBy(point => point.Date))
            {
                AccountChartPoints.Add(point);
            }
        }

        BuildAccountChartAxes();
        BuildAccountChartSeries();

        OnPropertyChanged(nameof(AccountXAxes));
    }

    private async Task LoadUpcomingTransactionsAsync()
    {
        UpcomingTransactions.Clear();

        var startDate = DateTime.Today.AddDays(1);
        var endDate = DateTime.Today.AddDays(7);

        var accounts =
            await databaseService.GetAccountsAsync();

        var activeAccounts = accounts
            .Where(account => account.IsActive)
            .ToList();

        foreach (var account in activeAccounts)
        {
            var transactions =
                await databaseService.GetProjectedTransactionsAsync(
                    account.Id,
                    startDate,
                    endDate);

            foreach (var transaction in transactions)
            {
                transaction.AccountName = account.Name;

                UpcomingTransactions.Add(transaction);
            }
        }

        var sortedTransactions = UpcomingTransactions
            .OrderBy(transaction => transaction.Date)
            .ToList();

        UpcomingTransactions.Clear();

        foreach (var transaction in sortedTransactions)
        {
            UpcomingTransactions.Add(transaction);
        }
    }

    private void BuildAccountChartSeries()
    {
        AccountSeries.Clear();

        var groupedAccounts = AccountChartPoints
            .GroupBy(point => new
            {
                point.AccountId,
                point.AccountName
            });

        foreach (var accountGroup in groupedAccounts)
        {
            var orderedPoints = accountGroup
                .OrderBy(point => point.Date)
                .ToList();

            // Tatsächliche Kontostandsentwicklung
            var actualCapitalValues = orderedPoints
                .Where(point => !point.IsProjected)
                .Select(point =>
                    new DateTimePoint(
                        point.Date,
                        (double)point.Capital))
                .ToArray();

            // Prognostizierte Kontostandsentwicklung
            var projectedCapitalValues = orderedPoints
                .Where(point => point.IsProjected)
                .Select(point =>
                    new DateTimePoint(
                        point.Date,
                        (double)point.Capital))
                .ToArray();

            var lastActualPoint = orderedPoints
                .Where(point => !point.IsProjected)
                .OrderBy(point => point.Date)
                .LastOrDefault();

            // Tatsächliche Belastungen
            var actualBelastungValues = orderedPoints
                .Where(point =>
                    !point.IsProjected &&
                    point.Belastung > 0)
                .Select(point =>
                    new DateTimePoint(
                        point.Date,
                        (double)point.Belastung))
                .ToArray();

            // Prognostizierte Belastungen
            var projectedBelastungValues = orderedPoints
                .Where(point =>
                    point.IsProjected &&
                    point.Belastung > 0)
                .Select(point =>
                    new DateTimePoint(
                        point.Date,
                        (double)point.Belastung))
                .ToArray();

            AccountSeries.Add(
                new LineSeries<DateTimePoint>
                {
                    Name =
                        $"{accountGroup.Key.AccountName} – Kontostand",

                    Values = actualCapitalValues,

                    Fill = null,

                    GeometrySize = 6
                });

            if (projectedCapitalValues.Length > 0 && lastActualPoint is not null)
            {
                var projectionValues =
                    new List<DateTimePoint>
                    {
            new DateTimePoint(
                lastActualPoint.Date,
                (double)lastActualPoint.Capital)
                    };

                projectionValues.AddRange(projectedCapitalValues);

                AccountSeries.Add(
                    new LineSeries<DateTimePoint>
                    {
                        Name =
                            $"{accountGroup.Key.AccountName} – Prognose",

                        Values = projectionValues,

                        Fill = null,

                        GeometrySize = 6,

                        LineSmoothness = 0,

                        Stroke = new SolidColorPaint(
                            SKColors.Gray)
                        {
                            StrokeThickness = 3
                        }
                    });
            }

            AccountSeries.Add(
                new LineSeries<DateTimePoint>
                {
                    Name =
                        $"{accountGroup.Key.AccountName} – Belastung",

                    Values = actualBelastungValues,

                    GeometrySize = 10,

                    Fill = null
                });

            if (projectedBelastungValues.Length > 0)
            {
                AccountSeries.Add(
                    new LineSeries<DateTimePoint>
                    {
                        Name =
                            $"{accountGroup.Key.AccountName} – Belastung (Prognose)",

                        Values = projectedBelastungValues,

                        GeometrySize = 10,

                        Stroke = new SolidColorPaint(
                            SKColors.DarkRed),

                        Fill = null
                    });
            }
        }
    }

    private void BuildAccountChartAxes()
    {
        AccountXAxes =
        [
            new DateTimeAxis(
            TimeSpan.FromDays(1),
            date => date.ToString("dd.MM."))
        ];
    }
}