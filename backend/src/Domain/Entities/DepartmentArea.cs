namespace UrbanIssue.Domain.Entities;

public class DepartmentArea
{
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public int AreaId { get; set; }
    public Area? Area { get; set; }
}
