using UrbanIssue.Application.DTOs;

namespace UrbanIssue.Application.Interfaces;

public interface IReportService
{
    Task<Guid> CreateReportAsync(Guid citizenId, CreateReportRequest request);
    Task<List<ReportSummaryDto>> GetNearbyDuplicatesAsync(decimal lat, decimal lng, int categoryId, double radiusMeters = 100);
    Task<List<ReportSummaryDto>> GetPublicReportsAsync(string? status, int? categoryId, int? areaId, DateTime? from, DateTime? to);
    Task UpvoteAsync(Guid reportId, Guid userId);
    Task AssignAsync(Guid reportId, AssignReportRequest request, Guid actorUserId);
    Task UpdateStatusAsync(Guid reportId, UpdateReportStatusRequest request, Guid actorUserId);
    Task<List<CategoryDto>> GetActiveCategoriesAsync();
    Task<List<AreaDto>> GetActiveAreasAsync();
    Task<List<DepartmentDto>> GetActiveDepartmentsAsync();
    Task<List<ReportSummaryDto>> GetReportsForStaffAsync(int? departmentId);
    Task<DashboardSummaryDto> GetAdminDashboardSummaryAsync();
}
