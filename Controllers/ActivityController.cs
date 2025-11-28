using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId:int}/[controller]")]
[Authorize]
public class ActivityController : ControllerBase
{
    private readonly IActivityService _activity;
    public ActivityController(IActivityService activity) { _activity = activity; }

    [HttpGet("issues/{issueId:int}")]
    public async Task<IActionResult> IssueActivity(int projectId, int issueId)
    {
        var list = await _activity.GetByIssueAsync(issueId);
        return Ok(list);
    }

    [HttpGet]
    public async Task<IActionResult> ProjectActivity(int projectId)
    {
        var list = await _activity.GetByProjectAsync(projectId);
        return Ok(list);
    }
}
