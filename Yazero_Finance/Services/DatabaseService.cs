using SQLite;
using Yazero_Finance.Models;

namespace Yazero_Finance.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? database;

    private async Task InitAsync()
    {
        if (database is not null)
            return;

        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "yazero_finance.db3");

        database = new SQLiteAsyncConnection(databasePath);

        await database.CreateTableAsync<Account>();
        await database.CreateTableAsync<Transaction>();
        await database.CreateTableAsync<Category>();
        await database.CreateTableAsync<TransactionSeries>();
        await SeedCategoriesAsync();
    }

    public async Task<List<Account>> GetAccountsAsync()
    {
        await InitAsync();

        return await database!
            .Table<Account>()
            .ToListAsync();
    }

    public async Task<Account?> GetAccountAsync(Guid id)
    {
        await InitAsync();

        return await database!
            .Table<Account>()
            .Where(account => account.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveAccountAsync(Account account)
    {
        await InitAsync();

        return await database!.InsertOrReplaceAsync(account);
    }

    public async Task<int> DeleteAccountAsync(Account account)
    {
        await InitAsync();

        return await database!.DeleteAsync(account);
    }

    public async Task<List<Transaction>> GetTransactionsAsync()
    {
        await InitAsync();

        return await database!
            .Table<Transaction>()
            .OrderByDescending(transaction => transaction.Date)
            .ToListAsync();
    }

    public async Task<List<Transaction>> GetTransactionsForAccountAsync(
    Guid accountId)
    {
        await InitAsync();

        return await database!
            .Table<Transaction>()
            .Where(transaction => transaction.AccountId == accountId)
            .OrderBy(transaction => transaction.Date)
            .ToListAsync();
    }

    public async Task<List<AccountChartPoint>> GetAccountChartPointsAsync(
    Guid accountId)
    {
        await InitAsync();

        var account = await GetAccountAsync(accountId);

        if (account is null)
            return new List<AccountChartPoint>();

        var transactions =
            await GetTransactionsForAccountAsync(accountId);

        var appliedTransactions = transactions
            .Where(transaction => transaction.IsAppliedToAccount)
            .OrderBy(transaction => transaction.Date)
            .ToList();

        if (appliedTransactions.Count == 0)
            return new List<AccountChartPoint>();

        // Aktuellen Kontostand rückwärts auf den Stand
        // vor der ersten dargestellten Buchung zurückrechnen.
        decimal capital = account.Balance;

        foreach (var transaction in appliedTransactions)
        {
            if (transaction.Type == TransactionType.Income)
            {
                capital -= transaction.Amount;
            }
            else if (transaction.Type == TransactionType.Expense)
            {
                capital += transaction.Amount;
            }
        }

        // Mehrere Buchungen am selben Tag werden zusammengefasst.
        var dailyTransactions = appliedTransactions
            .GroupBy(transaction => transaction.Date.Date)
            .OrderBy(group => group.Key);

        var points = new List<AccountChartPoint>();

        // Startpunkt vor der ersten Buchung.
        // Dieser zeigt den Kontostand vor der ersten Transaktion.
        var firstTransactionDate = dailyTransactions
            .Select(group => group.Key)
            .First();

        var previousDay = firstTransactionDate.AddDays(-1);

        points.Add(new AccountChartPoint
        {
            Date = previousDay,
            AccountId = account.Id,
            AccountName = account.Name,
            Capital = capital,
            Belastung = 0,
            Einnahme = 0
        });

        foreach (var day in dailyTransactions)
        {
            decimal dailyIncome = day
                .Where(transaction => transaction.Type == TransactionType.Income)
                .Sum(transaction => transaction.Amount);

            decimal dailyExpenses = day
                .Where(transaction => transaction.Type == TransactionType.Expense)
                .Sum(transaction => transaction.Amount);

            capital += dailyIncome;
            capital -= dailyExpenses;

            points.Add(new AccountChartPoint
            {
                Date = day.Key,
                AccountId = account.Id,
                AccountName = account.Name,
                Capital = capital,
                Belastung = dailyExpenses,
                Einnahme = dailyIncome
            });
        }

        return points;
    }

    public async Task<Transaction?> GetTransactionAsync(Guid id)
    {
        await InitAsync();

        return await database!
            .Table<Transaction>()
            .Where(transaction => transaction.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<TransactionSeries>> GetTransactionSeriesAsync()
    {
        await InitAsync();

        return await database!
            .Table<TransactionSeries>()
            .OrderBy(series => series.Title)
            .ToListAsync();
    }

    public async Task<List<TransactionSeries>> GetActiveTransactionSeriesAsync()
    {
        await InitAsync();

        return await database!
            .Table<TransactionSeries>()
            .Where(series => series.IsActive)
            .OrderBy(series => series.StartDate)
            .ToListAsync();
    }
    private DateTime GetNextTransactionSeriesDate(
    DateTime currentDate,
    TransactionSeriesInterval interval)
    {
        return interval switch
        {
            TransactionSeriesInterval.Weekly =>
                currentDate.AddDays(7),

            TransactionSeriesInterval.Monthly =>
                currentDate.AddMonths(1),

            TransactionSeriesInterval.Yearly =>
                currentDate.AddYears(1),

            _ => currentDate
        };
    }

    public async Task GenerateDueTransactionSeriesAsync()
    {
        await InitAsync();

        var transactionSeries =
            await GetActiveTransactionSeriesAsync();

        var today = DateTime.Today;

        foreach (var series in transactionSeries)
        {
            var nextDate = series.LastGeneratedDate is null
                ? series.StartDate.Date
                : GetNextTransactionSeriesDate(
                    series.LastGeneratedDate.Value.Date,
                    series.Interval);

            while (nextDate <= today)
            {
                if (series.EndDate is not null &&
                    nextDate > series.EndDate.Value.Date)
                {
                    break;
                }

                var transaction = new Transaction
                {
                    Id = Guid.NewGuid(),

                    AccountId = series.AccountId,

                    Title = series.Title,

                    Amount = series.Amount,

                    Type = series.Type,

                    Category = series.Category,

                    Note = series.Note,

                    Date = nextDate
                };

                await SaveTransactionAsync(transaction);
                await ApplyTransactionAsync(transaction);

                series.LastGeneratedDate = nextDate;

                await SaveTransactionSeriesAsync(series);

                nextDate = GetNextTransactionSeriesDate(
                    nextDate,
                    series.Interval);
            }
        }
    }

    public async Task<TransactionSeries?> GetTransactionSeriesAsync(Guid seriesId)
    {
        await InitAsync();

        return await database!
            .Table<TransactionSeries>()
            .FirstOrDefaultAsync(series => series.Id == seriesId);
    }

    public async Task<int> SaveTransactionSeriesAsync(
        TransactionSeries transactionSeries)
    {
        await InitAsync();

        return await database!
            .InsertOrReplaceAsync(transactionSeries);
    }

    public async Task<int> DeleteTransactionSeriesAsync(
        TransactionSeries transactionSeries)
    {
        await InitAsync();

        return await database!
            .DeleteAsync(transactionSeries);
    }

    public async Task<int> SaveTransactionAsync(Transaction transaction)
    {
        await InitAsync();

        return await database!.InsertOrReplaceAsync(transaction);
    }

    public async Task<int> ApplyTransactionAsync(Transaction transaction)
    {
        await InitAsync();

        if (transaction.IsAppliedToAccount)
            return 0;

        var account = await GetAccountAsync(transaction.AccountId);

        if (account is null)
            return 0;

        if (transaction.Type == TransactionType.Income)
        {
            account.Balance += transaction.Amount;
        }
        else if (transaction.Type == TransactionType.Expense)
        {
            account.Balance -= transaction.Amount;
        }

        await database!.UpdateAsync(account);

        transaction.IsAppliedToAccount = true;

        return await database.UpdateAsync(transaction);
    }
    public async Task<int> RevertTransactionAsync(Transaction transaction)
    {
        await InitAsync();

        if (!transaction.IsAppliedToAccount)
            return 0;

        var account = await GetAccountAsync(transaction.AccountId);

        if (account is null)
            return 0;

        if (transaction.Type == TransactionType.Income)
        {
            account.Balance -= transaction.Amount;
        }
        else if (transaction.Type == TransactionType.Expense)
        {
            account.Balance += transaction.Amount;
        }

        await database!.UpdateAsync(account);

        transaction.IsAppliedToAccount = false;

        return await database.UpdateAsync(transaction);
    }
    public async Task<int> DeleteTransactionAsync(Transaction transaction)
    {
        await InitAsync();

        return await database!.DeleteAsync(transaction);
    }
    public async Task<List<Category>> GetCategoriesAsync()
    {
        await InitAsync();

        return await database!
            .Table<Category>()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .ToListAsync();
    }
    public async Task<int> SaveCategoryAsync(Category category)
    {
        await InitAsync();

        return await database!.InsertOrReplaceAsync(category);
    }

    private async Task SeedCategoriesAsync()
    {
        var existingCategories = await database!
            .Table<Category>()
            .ToListAsync();

        if (existingCategories.Count > 0)
            return;

        var defaultCategories = new Dictionary<string, TransactionType>
        {
            ["Gehalt"] = TransactionType.Income,
            ["Lebensmittel"] = TransactionType.Expense,
            ["Wohnen"] = TransactionType.Expense,
            ["Transport"] = TransactionType.Expense,
            ["Freizeit"] = TransactionType.Expense,
            ["Shopping"] = TransactionType.Expense,
            ["Abonnements"] = TransactionType.Expense,
            ["Versicherungen"] = TransactionType.Expense,
            ["Gesundheit"] = TransactionType.Expense,
            ["Reisen"] = TransactionType.Expense,
            ["Bildung"] = TransactionType.Expense,
            ["Sonstiges"] = TransactionType.Expense
        };

        foreach (var category in defaultCategories)
        {
            await database.InsertAsync(new Category
            {
                Id = Guid.NewGuid(),
                Name = category.Key,
                Type = category.Value
            });
        }
    }

    public async Task<Category?> GetCategoryAsync(Guid id)
    {
        await InitAsync();

        return await database!
            .Table<Category>()
            .Where(category => category.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> DeactivateCategoryAsync(Category category)
    {
        await InitAsync();

        category.IsActive = false;

        return await database!.UpdateAsync(category);
    }

    public async Task<List<Transaction>> GetProjectedTransactionsAsync(
    Guid accountId,
    DateTime startDate,
    DateTime endDate)
    {
        await InitAsync();

        var seriesList = await database!
            .Table<TransactionSeries>()
            .Where(series =>
                series.AccountId == accountId &&
                series.IsActive)
            .ToListAsync();

        System.Diagnostics.Debug.WriteLine(
    $"Serien für {accountId}: {seriesList.Count}");

        var projectedTransactions = new List<Transaction>();

        foreach (var series in seriesList)
        {
            System.Diagnostics.Debug.WriteLine(
    $"Serie: {series.Title} | Start: {series.StartDate:dd.MM.yyyy} | " +
    $"Nächste: {series.NextExecutionDate:dd.MM.yyyy} | " +
    $"Aktiv: {series.IsActive}");
            var executionDate = series.NextExecutionDate;

            while (executionDate is not null &&
                   executionDate.Value.Date <= endDate.Date)
            {
                if (executionDate.Value.Date >= startDate.Date)
                {
                    projectedTransactions.Add(
                        new Transaction
                        {
                            Id = Guid.NewGuid(),
                            AccountId = series.AccountId,
                            Title = series.Title,
                            Amount = series.Amount,
                            Type = series.Type,
                            Category = series.Category,
                            Note = series.Note,
                            Date = executionDate.Value.Date,
                            CreatedAt = DateTime.UtcNow,
                            IsAppliedToAccount = false
                        });
                }

                executionDate = series.Interval switch
                {
                    TransactionSeriesInterval.Weekly =>
                        executionDate.Value.AddDays(7),

                    TransactionSeriesInterval.Monthly =>
                        executionDate.Value.AddMonths(1),

                    TransactionSeriesInterval.Yearly =>
                        executionDate.Value.AddYears(1),

                    _ => null
                };

                if (series.EndDate is not null &&
                    executionDate is not null &&
                    executionDate.Value.Date > series.EndDate.Value.Date)
                {
                    executionDate = null;
                }
            }
        }

        return projectedTransactions
            .OrderBy(transaction => transaction.Date)
            .ToList();
    }
}