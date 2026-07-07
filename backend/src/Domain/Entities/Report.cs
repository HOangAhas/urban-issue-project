using UrbanIssue.Domain.Enums;

namespace UrbanIssue.Domain.Entities;

public class Report
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CitizenId { get; set; }
    public User? Citizen { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int AreaId { get; set; }
    public Area? Area { get; set; }

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public Guid? AssignedStaffId { get; set; }
    public User? AssignedStaff { get; set; }

    public Guid? DuplicateOfReportId { get; set; }
    public Report? DuplicateOfReport { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    
    public ReportPriority Priority { get; set; } = ReportPriority.Medium;
    public ReportStatus Status { get; set; } = ReportStatus.New;
    
    public DateTime? DueAt { get; set; }
    public bool IsEscalated { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public ICollection<Report> DuplicateReports { get; set; } = new List<Report>();
    public ICollection<ReportImage> Images { get; set; } = new List<ReportImage>();
    public ICollection<StatusUpdate> StatusUpdates { get; set; } = new List<StatusUpdate>();
    public ICollection<Upvote> Upvotes { get; set; } = new List<Upvote>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<AssignmentHistory> AssignmentHistories { get; set; } = new List<AssignmentHistory>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<EscalationLog> EscalationLogs { get; set; } = new List<EscalationLog>();
}
