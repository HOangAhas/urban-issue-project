using UrbanIssue.Domain.Enums;

namespace UrbanIssue.Domain.Entities;

public class AssignmentHistory
{
    public int Id { get; set; }
    public Guid ReportId { get; set; }
    public Report? Report { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public Guid? AssignedStaffId { get; set; }
    public User? AssignedStaff { get; set; }

    public Guid? AssignedByUserId { get; set; }
    public User? AssignedByUser { get; set; }

    public AssignmentType AssignmentType { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UnassignedAt { get; set; }
}
