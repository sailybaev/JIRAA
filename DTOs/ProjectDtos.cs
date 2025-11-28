namespace TaskManager.Api.DTOs;

public record ProjectCreateDto(string Name, string? Description);
public record ProjectDto(int Id, string Name, string? Description, int OwnerId, DateTime CreatedAt);
public record ProjectMemberDto(int UserId);
