namespace UrbanIssue.Domain.Entities;

public class Area
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentAreaId { get; set; }
    public Area? ParentArea { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<Area> ChildAreas { get; set; } = new List<Area>();
    public ICollection<DepartmentArea> DepartmentAreas { get; set; } = new List<DepartmentArea>();
    public ICollection<RoutingRule> RoutingRules { get; set; } = new List<RoutingRule>();
    public ICollection<Report> Reports { get; set; } = new List<Report>();
}
