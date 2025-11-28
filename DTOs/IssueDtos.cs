using TaskManager.Api.Models;

namespace TaskManager.Api.DTOs;

public record IssueCreateDto(string Title, string? Description, IssueType Type, IssuePriority Priority, int? AssigneeId);
public record IssueUpdateDto(string? Title, string? Description, IssueType? Type, IssuePriority? Priority, int? AssigneeId);
public record IssueStatusUpdateDto(string Status);
public record IssueDto(int Id, int ProjectId, string Title, string? Description, IssueType Type, IssuePriority Priority, IssueStatus Status, int? AssigneeId, int ReporterId, DateTime CreatedAt, DateTime? UpdatedAt);
