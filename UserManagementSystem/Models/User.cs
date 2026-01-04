using SQLite;
using System.ComponentModel.DataAnnotations;

namespace UserManagementSystem.Models;

public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [Required]
    public string Email { get; set; } = string.Empty;
    
    // SQLite-PCL doesn't handle "Navigation Properties" automatically, 
    // so we just store the ID.
    public int GroupId { get; set; }
}
