namespace Auth.Domain.Options;

public class MediaTypeSettings
{
    public long MaxSize { get; set; }
    public string[] AllowedExtensions { get; set; } = Array.Empty<string>();
    public bool CreateThumbnail { get; set; } = false;
    public bool RequireCompression { get; set; } = false;
}
