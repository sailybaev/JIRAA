using TaskManager.Api.DTOs;

namespace TaskManager.Api.Services;

public interface IIssueService
{
    Task<IssueDto> CreateAsync(int projectId, IssueCreateDto dto, int reporterId);
    
    Task<IEnumerable<IssueDto>> GetByProjectAsync(int projectId);
    Task<IssueDto?> GetByIdAsync(int issueId);
    Task UpdateAsync(int issueId, IssueUpdateDto dto);
    Task ChangeStatusAsync(int issueId, string status);
    Task DeleteAsync(int issueId);
}
