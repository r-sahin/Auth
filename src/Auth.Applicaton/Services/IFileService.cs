using Auth.Domain.Entities.FileUpload;
using Auth.Domain.Results;
using Microsoft.AspNetCore.Http;

namespace Auth.Applicaton.Services;
public interface IFileService
{
    Task<Result<FileUploadResult>> UploadFileAsync(IFormFile file, string mediaType, Guid? uploadedBy = null);
    Task<Result<FileUploadResult>> UploadFileStreamAsync(Stream fileStream, string fileName, string contentType, string mediaType, Guid? uploadedBy = null);
    Task<Result> DeleteFileAsync(Guid fileId);
    Task<Result<FileUpload>> GetFileAsync(Guid fileId);
    Task ProcessFileAsync(Guid fileId);
}
public class FileUploadResult
{
    public Guid FileId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string Status { get; set; } = string.Empty;
}