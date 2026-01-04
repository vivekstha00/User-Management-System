using UserManagementSystem.Models;

namespace UserManagementSystem.Services;

public class GroupService : DatabaseService
{
    private bool _initialized;

    public async Task InitializeAsync()
    {
        Console.WriteLine($"GroupService {_initialized}");
        
        if (_initialized) return;

        await _db.CreateTableAsync<Group>();
        await SeedGroupsAsync();
        Console.WriteLine("hello");

        _initialized = true;
    }

    private async Task SeedGroupsAsync()
    {
        if (await _db.Table<Group>().CountAsync() == 0)
        {
            await _db.InsertAllAsync(new[]
            {
                new Group { Name = "Admin" },
                new Group { Name = "Editor" },
                new Group { Name = "Viewer" }
            });
        }
    }

    public Task<List<Group>> GetGroupsAsync() =>
        _db.Table<Group>().ToListAsync();

    public Task<Group> GetGroupByIdAsync(int id) =>
        _db.Table<Group>()
            .Where(g => g.Id == id)
            .FirstOrDefaultAsync();
}

