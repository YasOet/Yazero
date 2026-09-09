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
}