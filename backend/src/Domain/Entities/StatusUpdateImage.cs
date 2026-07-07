namespace UrbanIssue.Domain.Entities;

public class StatusUpdateImage
{
    public int Id { get; set; }
    public int StatusUpdateId { get; set; }
    public StatusUpdate? StatusUpdate { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
