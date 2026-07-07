namespace UrbanIssue.Domain.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<DepartmentCategory> DepartmentCategories { get; set; } = new List<DepartmentCategory>();
    public ICollection<RoutingRule> RoutingRules { get; set; } = new List<RoutingRule>();
    public ICollection<SLAConfig> SlaConfigs { get; set; } = new List<SLAConfig>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
