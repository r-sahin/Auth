using Auth.Domain.Entities.User;

namespace Auth.Domain.Entities.FileUpload;
public class FileUpload : BaseEntity
{
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string MediaType { get; set; } = string.Empty;
    public string Status { get; set; } = "pending";
    public string? ProcessingError { get; set; }
    public Guid? UploadedBy { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public string? ThumbnailPath { get; set; }
    public string? MetaData { get; set; }

    public virtual AppUser? UploadedByUser { get; set; }
}
