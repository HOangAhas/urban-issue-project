namespace UrbanIssue.Domain.Entities;

public class Upvote
{
    public int Id { get; set; }
    public Guid ReportId { get; set; }
    public Report? Report { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
