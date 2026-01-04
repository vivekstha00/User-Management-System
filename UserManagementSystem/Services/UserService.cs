using UserManagementSystem.Models;

namespace UserManagementSystem.Services;

public class UserService : DatabaseService
{
    private bool _initialized;

    public async Task InitializeAsync()
    {
        Console.WriteLine($"UserService {_initialized}");
        if (_initialized) return;

        await _db.CreateTableAsync<User>();
        _initialized = true;
    }

    public Task<List<User>> GetUsersAsync() =>
        _db.Table<User>().ToListAsync();

    public Task<int> SaveUserAsync(User user)
    {
        return user.Id != 0
            ? _db.UpdateAsync(user)
            : _db.InsertAsync(user);
    }

    public Task<int> DeleteUserAsync(User user) =>
        _db.DeleteAsync(user);
}
