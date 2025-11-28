namespace TaskManager.Api.Services;

public interface IAttachmentService
{
    Task<string> SaveFileAsync(int issueId, string fileName, string contentType, byte[] data);
    Task DeleteAsync(int attachmentId);
}
