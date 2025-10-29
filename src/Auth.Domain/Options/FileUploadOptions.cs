namespace Auth.Domain.Options;

public class FileUploadOptions
{
    public string StoragePath { get; set; } = "uploads";
    public long MaxFileSize { get; set; } = 10 * 1024 * 1024; // 10MB
    public Dictionary<string, MediaTypeSettings> MediaTypes { get; set; } = new()
    {
        ["image"] = new()
        {
            MaxSize = 5 * 1024 * 1024,
            AllowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" },
            CreateThumbnail = true
        },
        ["video"] = new()
        {
            MaxSize = 100 * 1024 * 1024,
            AllowedExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv" },
            CreateThumbnail = true
        },
        ["audio"] = new()
        {
            MaxSize = 50 * 1024 * 1024,
            AllowedExtensions = new[] { ".mp3", ".wav", ".ogg", ".m4a" }
        },
        ["document"] = new()
        {
            MaxSize = 10 * 1024 * 1024,
            AllowedExtensions = new[] { ".pdf", ".doc", ".docx", ".txt" }
        }
    };
}
