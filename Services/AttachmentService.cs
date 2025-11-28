using TaskManager.Api.Data;
using TaskManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace TaskManager.Api.Services;

public class AttachmentService : IAttachmentService
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;
    public AttachmentService(ApplicationDbContext db, IWebHostEnvironment env) { _db = db; _env = env; }

    public async Task<string> SaveFileAsync(int issueId, string fileName, string contentType, byte[] data)
    {
        if (!await _db.Issues.AnyAsync(i => i.Id == issueId)) throw new Exception("Issue not found");
        var folder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", issueId.ToString());
        Directory.CreateDirectory(folder);
        var filePath = Path.Combine(folder, fileName);
        await File.WriteAllBytesAsync(filePath, data);
        

        var a = new Attachment { IssueId = issueId, FileName = fileName, ContentType = contentType, FilePath = filePath };
        _db.Attachments.Add(a);
        await _db.SaveChangesAsync();
        return filePath;
    }

    public async Task DeleteAsync(int attachmentId)
    {
        var a = await _db.Attachments.FindAsync(attachmentId);
        if (a == null) return;
        if (File.Exists(a.FilePath)) File.Delete(a.FilePath);
        _db.Attachments.Remove(a);
        await _db.SaveChangesAsync();
    }
}
