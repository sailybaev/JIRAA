using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.DTOs;
using TaskManager.Api.Models;

namespace TaskManager.Api.Services;

public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _db;
    public CommentService(ApplicationDbContext db) { _db = db; }

    public async Task<CommentDto> AddAsync(int issueId, int authorId, CommentCreateDto dto)
    {
        if (!await _db.Issues.AnyAsync(i => i.Id == issueId)) throw new Exception("Issue not found");
        var c = new Comment { IssueId = issueId, AuthorId = authorId, Text = dto.Text };
        _db.Comments.Add(c);
        await _db.SaveChangesAsync();
        return new CommentDto(c.Id, c.IssueId, c.AuthorId, c.Text, c.CreatedAt);
    }

    public async Task<IEnumerable<CommentDto>> GetByIssueAsync(int issueId)
    {
        var list = await _db.Comments.Where(c => c.IssueId == issueId).ToListAsync();
        return list.Select(c => new CommentDto(c.Id, c.IssueId, c.AuthorId, c.Text, c.CreatedAt));
    }

    public async Task DeleteAsync(int commentId, int userId, bool isAdmin)
    {
        var c = await _db.Comments.FindAsync(commentId);
        if (c == null) return;
        if (c.AuthorId != userId && !isAdmin) throw new Exception("Not allowed");
        _db.Comments.Remove(c);
        await _db.SaveChangesAsync();
    }
}
