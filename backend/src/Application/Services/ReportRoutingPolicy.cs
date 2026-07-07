namespace UrbanIssue.Application.Services;

public static class ReportRoutingPolicy
{
    public static int? GetDefaultDepartmentId(int categoryId)
    {
        return categoryId switch
        {
            1 or 10 => 4,      // Road maintenance and sidewalk violations
            2 or 8 or 9 => 1,  // Lighting, traffic lights, cable issues
            3 => 3,            // Waste and sanitation
            4 or 5 or 7 => 2,  // Drainage, manholes, local flooding
            6 => 5,            // Urban trees
            _ => null
        };
    }
}
