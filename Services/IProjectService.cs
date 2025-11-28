using TaskManager.Api.DTOs;

namespace TaskManager.Api.Services;

public interface IProjectService
{
    Task<ProjectDto> CreateAsync(ProjectCreateDto dto, int ownerId);
    Task<IEnumerable<ProjectDto>> GetAllAsync(int userId);
    Task<ProjectDto?> GetByIdAsync(int projectId);
    Task AddMemberAsync(int projectId, int userId);
    Task RemoveMemberAsync(int projectId, int userId);
}
