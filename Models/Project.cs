using System.ComponentModel.DataAnnotations;

namespace TaskManager.Api.Models;

public class Project
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public int OwnerId { get; set; }
    public User? Owner { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Issue>? Issues { get; set; }
    public ICollection<ProjectMember>? Members { get; set; }
}
