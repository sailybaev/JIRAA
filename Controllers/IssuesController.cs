using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskManager.Api.DTOs;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId:int}/[controller]")]
[Authorize]
public class IssuesController : ControllerBase
{
    private readonly IIssueService _issues;
    private readonly IActivityService _activity;
    public IssuesController(IIssueService issues, IActivityService activity) { _issues = issues; _activity = activity; }
    private int CurrentUserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create(int projectId, IssueCreateDto dto)
    {
        var r = await _issues.CreateAsync(projectId, dto, CurrentUserId);
        await _activity.LogAsync(CurrentUserId, "Issue", r.Id.ToString(), "Created");
        return CreatedAtAction(nameof(GetById), new { projectId = projectId, issueId = r.Id }, r);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int projectId)
    {
        var list = await _issues.GetByProjectAsync(projectId);
        return Ok(list);
    }

    [HttpGet("../issues/{issueId:int}", Name = "GetById")]
    public async Task<IActionResult> GetById(int projectId, int issueId)
    {
        var i = await _issues.GetByIdAsync(issueId);
        if (i == null) return NotFound();
        return Ok(i);
    }

    [HttpPut("../issues/{issueId:int}")]
    public async Task<IActionResult> Update(int projectId, int issueId, IssueUpdateDto dto)
    {
        await _issues.UpdateAsync(issueId, dto);
        await _activity.LogAsync(CurrentUserId, "Issue", issueId.ToString(), "Updated");
        return NoContent();
    }

    [HttpPatch("../issues/{issueId:int}/status")]
    public async Task<IActionResult> ChangeStatus(int projectId, int issueId, [FromBody] IssueStatusUpdateDto dto)
    {
        await _issues.ChangeStatusAsync(issueId, dto.Status);
        await _activity.LogAsync(CurrentUserId, "Issue", issueId.ToString(), "StatusChanged", newValue: dto.Status);
        return NoContent();
    }

    [HttpDelete("../issues/{issueId:int}")]
    public async Task<IActionResult> Delete(int projectId, int issueId)
    {
        await _issues.DeleteAsync(issueId);
        await _activity.LogAsync(CurrentUserId, "Issue", issueId.ToString(), "Deleted");
        return NoContent();
    }
}
