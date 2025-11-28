using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

public class ActivityService : IActivityService
{
    private readonly ApplicationDbContext _db;
    public ActivityService(ApplicationDbContext db) { _db = db; }

    public async Task LogAsync(int? userId, string entityType, string entityId, string action, string? oldValue = null, string? newValue = null)
    {
        _db.ActivityLogs.Add(new ActivityLog { UserId = userId, EntityType = entityType, EntityId = entityId, Action = action, OldValue = oldValue, NewValue = newValue });
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<ActivityLog>> GetByIssueAsync(int issueId)
    {
        return await _db.ActivityLogs.Where(a => a.EntityType == "Issue" && a.EntityId == issueId.ToString()).ToListAsync();
    }

    public async Task<IEnumerable<ActivityLog>> GetByProjectAsync(int projectId)
    {
        return await _db.ActivityLogs.Where(a => a.EntityType == "Project" && a.EntityId == projectId.ToString()).ToListAsync();
    }
}
