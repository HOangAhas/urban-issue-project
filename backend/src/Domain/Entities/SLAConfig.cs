using UrbanIssue.Domain.Enums;

namespace UrbanIssue.Domain.Entities;

public class SLAConfig
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ReportPriority Priority { get; set; }
    public int DurationHours { get; set; }
    public int WarningBeforeHours { get; set; }
    public int EscalateAfterHours { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
