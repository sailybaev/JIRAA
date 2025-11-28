namespace TaskManager.Api.DTOs;

public record CommentCreateDto(string Text);
public record CommentDto(int Id, int IssueId, int AuthorId, string Text, DateTime CreatedAt);
