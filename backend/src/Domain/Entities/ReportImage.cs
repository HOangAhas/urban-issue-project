namespace UrbanIssue.Domain.Entities;

public class ReportImage
{
    public int Id { get; set; }
    public Guid ReportId { get; set; }
    public Report? Report { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
