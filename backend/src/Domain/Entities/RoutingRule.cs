namespace UrbanIssue.Domain.Entities;

public class RoutingRule
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int AreaId { get; set; }
    public Area? Area { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public int PriorityOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
