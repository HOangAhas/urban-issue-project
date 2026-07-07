namespace UrbanIssue.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public int RoleId { get; set; }
    public Role? Role { get; set; }
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Report> ReportedReports { get; set; } = new List<Report>();
    public ICollection<Report> AssignedReports { get; set; } = new List<Report>();
    public ICollection<StatusUpdate> StatusUpdates { get; set; } = new List<StatusUpdate>();
    public ICollection<Upvote> Upvotes { get; set; } = new List<Upvote>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<AssignmentHistory> AssignmentHistories { get; set; } = new List<AssignmentHistory>();
    public ICollection<AssignmentHistory> CreatedAssignments { get; set; } = new List<AssignmentHistory>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<EscalationLog> InitiatedEscalations { get; set; } = new List<EscalationLog>();
    public ICollection<EscalationLog> ReceivedEscalations { get; set; } = new List<EscalationLog>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}
