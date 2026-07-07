namespace UrbanIssue.Domain.Entities;

public class EscalationLog
{
    public int Id { get; set; }
    public Guid ReportId { get; set; }
    public Report? Report { get; set; }

    public Guid? EscalatedByUserId { get; set; }
    public User? EscalatedByUser { get; set; }

    public Guid? EscalatedToUserId { get; set; }
    public User? EscalatedToUser { get; set; }

    public int? EscalatedToDepartmentId { get; set; }
    public Department? EscalatedToDepartment { get; set; }

    public string Reason { get; set; } = string.Empty;
    public int EscalationLevel { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
