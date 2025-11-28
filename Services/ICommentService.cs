using TaskManager.Api.DTOs;

namespace TaskManager.Api.Services;

public interface ICommentService
{
    Task<CommentDto> AddAsync(int issueId, int authorId, CommentCreateDto dto);
    Task<IEnumerable<CommentDto>> GetByIssueAsync(int issueId);
    Task DeleteAsync(int commentId, int userId, bool isAdmin);
}
