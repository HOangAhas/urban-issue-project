namespace UrbanIssue.Application.DTOs;

public record CreateReportRequest(
    string Title,
    string Description,
    int CategoryId,
    int AreaId,
    string Address,
    decimal Latitude,
    decimal Longitude,
    List<string>? ImageUrls
);

public record ReportSummaryDto(
    Guid Id,
    string Title,
    string Description,
    string Address,
    string CategoryName,
    string AreaName,
    string Status,
    string Priority,
    decimal Latitude,
    decimal Longitude,
    int UpvoteCount,
    DateTime CreatedAt,
    DateTime? DueAt,
    bool IsEscalated
);

public record UpdateReportStatusRequest(
    string NewStatus, 
    string? Note, 
    List<string>? ImageUrls
);

public record AssignReportRequest(
    int DepartmentId, 
    Guid? StaffId
);

public record CategoryDto(int Id, string Name, string? Description);
public record AreaDto(int Id, string Name, string Code, int? ParentAreaId);
public record DepartmentDto(int Id, string Name, string? Description);
public record CategoryReportCountDto(string CategoryName, int Count);
public record DashboardSummaryDto(
    int TotalReports,
    int NewReports,
    int AssignedReports,
    int InProgressReports,
    int ResolvedReports,
    int ClosedReports,
    int RejectedReports,
    List<CategoryReportCountDto> CategoryStats
);
