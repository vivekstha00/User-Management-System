using SQLite;

namespace UserManagementSystem.Models;

public class Group
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
}
