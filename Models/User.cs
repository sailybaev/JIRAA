using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Models;

public class User
{
    public int Id { get; set; }
    [Required] public string FullName { get; set; } = default!;
    [Required] public string Email { get; set; } = default!;
    [Required] public string PasswordHash { get; set; } = default!;
    public string Role { get; set; } = "User";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
