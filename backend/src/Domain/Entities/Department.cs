namespace UrbanIssue.Domain.Entities;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<DepartmentCategory> DepartmentCategories { get; set; } = new List<DepartmentCategory>();
    public ICollection<DepartmentArea> DepartmentAreas { get; set; } = new List<DepartmentArea>();
    public ICollection<RoutingRule> RoutingRules { get; set; } = new List<RoutingRule>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
    public ICollection<AssignmentHistory> AssignmentHistories { get; set; } = new List<AssignmentHistory>();
    public ICollection<EscalationLog> EscalationLogs { get; set; } = new List<EscalationLog>();
}
