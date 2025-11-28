using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManager.Api.DTOs;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/issues/{issueId:int}/[controller]")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _comments;
    private readonly IActivityService _activity;
    public CommentsController(ICommentService comments, IActivityService activity) { _comments = comments; _activity = activity; }
    private int CurrentUserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    private bool IsAdmin => User.IsInRole("Admin");

    [HttpPost]
    public async Task<IActionResult> Add(int issueId, CommentCreateDto dto)
    {
        var c = await _comments.AddAsync(issueId, CurrentUserId, dto);
        await _activity.LogAsync(CurrentUserId, "Comment", c.Id.ToString(), "Created");
        return CreatedAtAction(nameof(GetAll), new { issueId = issueId }, c);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int issueId)
    {
        var list = await _comments.GetByIssueAsync(issueId);
        return Ok(list);
    }

    [HttpDelete("{commentId:int}")]
    public async Task<IActionResult> Delete(int issueId, int commentId)
    {
        await _comments.DeleteAsync(commentId, CurrentUserId, IsAdmin);
        await _activity.LogAsync(CurrentUserId, "Comment", commentId.ToString(), "Deleted");
        return NoContent();
    }
}
