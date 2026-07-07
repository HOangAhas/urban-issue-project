namespace UrbanIssue.Domain.Entities;

public class Comment
{
    public int Id { get; set; }
    public Guid ReportId { get; set; }
    public Report? Report { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsComplaint { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
