namespace UrbanIssue.Domain.Entities;

public class DepartmentCategory
{
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
