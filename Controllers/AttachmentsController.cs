using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Api.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/issues/{issueId:int}/[controller]")]
[Authorize]
public class AttachmentsController : ControllerBase
{
    private readonly IAttachmentService _attachments;
    private readonly IActivityService _activity;
    public AttachmentsController(IAttachmentService attachments, IActivityService activity) { _attachments = attachments; _activity = activity; }

    [HttpPost]
    public async Task<IActionResult> Upload(int issueId)
    {
        var file = Request.Form.Files.FirstOrDefault();
        if (file == null) return BadRequest("No file");
        if (file.Length > 10 * 1024 * 1024) return BadRequest("File too large");
        var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var path = await _attachments.SaveFileAsync(issueId, file.FileName, file.ContentType, ms.ToArray());
        await _activity.LogAsync(null, "Attachment", issueId.ToString(), "Uploaded", newValue: file.FileName);
        return Ok(new { path });
    }
}
