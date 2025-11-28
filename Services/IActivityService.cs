using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

public interface IActivityService
{
    Task LogAsync(int? userId, string entityType, string entityId, string action, string? oldValue = null, string? newValue = null);
    Task<IEnumerable<ActivityLog>> GetByIssueAsync(int issueId);
    Task<IEnumerable<ActivityLog>> GetByProjectAsync(int projectId);
}
