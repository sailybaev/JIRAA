using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

public class IssueService : IIssueService
{
    private readonly ApplicationDbContext _db;
    public IssueService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IssueDto> CreateAsync(int projectId, IssueCreateDto dto, int reporterId)
    {
        if (!await _db.Projects.AnyAsync(p => p.Id == projectId)) throw new Exception("Project not found");
        var issue = new Issue
        {
            ProjectId = projectId,
            Title = dto.Title,
            Description = dto.Description,
            Type = dto.Type,
            Priority = dto.Priority,
            AssigneeId = dto.AssigneeId,
            ReporterId = reporterId
        };
        _db.Issues.Add(issue);
        await _db.SaveChangesAsync();
        return Map(issue);
    }

    public async Task<IEnumerable<IssueDto>> GetByProjectAsync(int projectId)
    {
        var issues = await _db.Issues.Where(i => i.ProjectId == projectId).ToListAsync();
        return issues.Select(Map);
    }

    public async Task<IssueDto?> GetByIdAsync(int issueId)
    {
        var i = await _db.Issues.FindAsync(issueId);
        if (i == null) return null;
        return Map(i);
    }

    public async Task UpdateAsync(int issueId, IssueUpdateDto dto)
    {
        var i = await _db.Issues.FindAsync(issueId);
        if (i == null) throw new Exception("Issue not found");
        if (dto.Title != null) i.Title = dto.Title;
        if (dto.Description != null) i.Description = dto.Description;
        if (dto.Type.HasValue) i.Type = dto.Type.Value;
        if (dto.Priority.HasValue) i.Priority = dto.Priority.Value;
        if (dto.AssigneeId.HasValue) i.AssigneeId = dto.AssigneeId;
        i.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task ChangeStatusAsync(int issueId, string status)
    {
        var i = await _db.Issues.FindAsync(issueId);
        if (i == null) throw new Exception("Issue not found");
        if (!Enum.TryParse(typeof(IssueStatus), status, true, out var st)) throw new Exception("Invalid status");
        i.Status = (IssueStatus)st!;
        i.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int issueId)
    {
        var i = await _db.Issues.FindAsync(issueId);
        if (i == null) return;
        _db.Issues.Remove(i);
        await _db.SaveChangesAsync();
    }

    private IssueDto Map(Issue i) => new IssueDto(i.Id, i.ProjectId, i.Title, i.Description, i.Type, i.Priority, i.Status, i.AssigneeId, i.ReporterId, i.CreatedAt, i.UpdatedAt);
}
