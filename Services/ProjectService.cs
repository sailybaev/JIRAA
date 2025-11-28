using AutoMapper;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

public class ProjectService : IProjectService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    public ProjectService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ProjectDto> CreateAsync(ProjectCreateDto dto, int ownerId)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description,
            OwnerId = ownerId
        };
        _db.Projects.Add(project);
        // add owner as member
        _db.ProjectMembers.Add(new ProjectMember { Project = project, UserId = ownerId });
        await _db.SaveChangesAsync();
        return new ProjectDto(project.Id, project.Name, project.Description, project.OwnerId, project.CreatedAt);
    }

    public async Task<IEnumerable<ProjectDto>> GetAllAsync(int userId)
    {
        var projects = await _db.Projects
            .Include(p => p.Members)
            .Where(p => p.OwnerId == userId || p.Members!.Any(m => m.UserId == userId))
            .ToListAsync();

        return projects.Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.OwnerId, p.CreatedAt));
    }

    public async Task<ProjectDto?> GetByIdAsync(int projectId)
    {
        var p = await _db.Projects.FindAsync(projectId);
        if (p == null) return null;
        return new ProjectDto(p.Id, p.Name, p.Description, p.OwnerId, p.CreatedAt);
    }

    public async Task AddMemberAsync(int projectId, int userId)
    {
        if (!await _db.Projects.AnyAsync(p => p.Id == projectId)) throw new Exception("Project not found");
        if (await _db.ProjectMembers.AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == userId)) return;
        _db.ProjectMembers.Add(new ProjectMember { ProjectId = projectId, UserId = userId });
        await _db.SaveChangesAsync();
    }

    public async Task RemoveMemberAsync(int projectId, int userId)
    {
        var pm = await _db.ProjectMembers.FindAsync(projectId, userId);
        if (pm == null) return;
        _db.ProjectMembers.Remove(pm);
        await _db.SaveChangesAsync();
    }
}
