using SQLite;

namespace UserManagementSystem.Services;


public abstract class DatabaseService
{
    protected readonly SQLiteAsyncConnection _db;

    protected DatabaseService()
    {
        var dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "user_mgmt.db3");
        Console.WriteLine(dbPath);

        _db = new SQLiteAsyncConnection(dbPath);
    }
}
