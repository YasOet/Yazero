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
}