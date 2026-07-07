using Microsoft.EntityFrameworkCore;
using UrbanIssue.Application.DTOs;
using UrbanIssue.Application.Interfaces;
using UrbanIssue.Domain.Entities;
using UrbanIssue.Domain.Enums;
using UrbanIssue.Infrastructure.Data;

namespace UrbanIssue.Application.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> CreateReportAsync(Guid citizenId, CreateReportRequest request)
    {
        var category = await _db.Categories.FindAsync(request.CategoryId)
            ?? throw new InvalidOperationException("Category not found");

        var priority = ReportPriority.Medium;
        
        // Find SLA Config for this category and priority
        var slaConfig = await _db.SlaConfigs
            .FirstOrDefaultAsync(sc => sc.CategoryId == request.CategoryId && sc.Priority == priority && sc.IsActive);
        
        DateTime? dueAt = null;
        if (slaConfig != null)
        {
            dueAt = DateTime.UtcNow.AddHours(slaConfig.DurationHours);
        }
        else
        {
            // Default SLA: 72 hours
            dueAt = DateTime.UtcNow.AddHours(72);
        }

        var routedDepartmentId = await ResolveDepartmentIdAsync(request.CategoryId, request.AreaId);
        var initialStatus = routedDepartmentId.HasValue ? ReportStatus.Assigned : ReportStatus.New;
        var now = DateTime.UtcNow;

        var report = new Report
        {
            CitizenId = citizenId,
            CategoryId = request.CategoryId,
            AreaId = request.AreaId,
            DepartmentId = routedDepartmentId,
            Title = request.Title,
            Description = request.Description,
            Address = request.Address,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Priority = priority,
            Status = initialStatus,
            DueAt = dueAt,
            IsEscalated = false,
            CreatedAt = now,
            AcknowledgedAt = routedDepartmentId.HasValue ? now : null
        };

        if (request.ImageUrls != null)
        {
            foreach (var url in request.ImageUrls)
            {
                report.Images.Add(new ReportImage
                {
                    ImageUrl = url,
                    OriginalFileName = Path.GetFileName(url),
                    ContentType = "image/jpeg",
                    FileSizeBytes = 0
                });
            }
        }

        _db.Reports.Add(report);

        // Add to StatusUpdates
        _db.StatusUpdates.Add(new StatusUpdate
        {
            ReportId = report.Id,
            UpdatedByUserId = citizenId,
            OldStatus = ReportStatus.New,
            NewStatus = initialStatus,
            Note = routedDepartmentId.HasValue
                ? "Báo cáo được tạo mới và tự động định tuyến đến đơn vị phụ trách"
                : "Báo cáo sự cố được tạo mới",
            CreatedAt = now
        });

        if (routedDepartmentId.HasValue)
        {
            _db.AssignmentHistories.Add(new AssignmentHistory
            {
                ReportId = report.Id,
                DepartmentId = routedDepartmentId.Value,
                AssignedByUserId = citizenId,
                AssignmentType = AssignmentType.Auto,
                AssignedAt = now
            });
        }

        await _db.SaveChangesAsync();
        return report.Id;
    }

    private async Task<int?> ResolveDepartmentIdAsync(int categoryId, int areaId)
    {
        var rule = await _db.RoutingRules
            .Where(r => r.CategoryId == categoryId && r.AreaId == areaId && r.IsActive)
            .OrderBy(r => r.PriorityOrder)
            .FirstOrDefaultAsync();

        return rule?.DepartmentId ?? ReportRoutingPolicy.GetDefaultDepartmentId(categoryId);
    }

    public async Task<List<ReportSummaryDto>> GetNearbyDuplicatesAsync(decimal lat, decimal lng, int categoryId, double radiusMeters = 100)
    {
        var candidates = await _db.Reports
            .Include(r => r.Category)
            .Include(r => r.Area)
            .Include(r => r.Upvotes)
            .Where(r => r.CategoryId == categoryId && r.Status != ReportStatus.Closed && r.Status != ReportStatus.Rejected)
            .ToListAsync();

        return candidates
            .Select(r => new { Report = r, Distance = HaversineMeters((double)lat, (double)lng, (double)r.Latitude, (double)r.Longitude) })
            .Where(x => x.Distance <= radiusMeters)
            .OrderBy(x => x.Distance)
            .Select(x => ToSummary(x.Report))
            .ToList();
    }

    public async Task<List<ReportSummaryDto>> GetPublicReportsAsync(string? status, int? categoryId, int? areaId, DateTime? from, DateTime? to)
    {
        var query = _db.Reports
            .Include(r => r.Category)
            .Include(r => r.Area)
            .Include(r => r.Upvotes)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ReportStatus>(status, true, out var st))
            query = query.Where(r => r.Status == st);
        if (categoryId.HasValue)
            query = query.Where(r => r.CategoryId == categoryId);
        if (areaId.HasValue)
            query = query.Where(r => r.AreaId == areaId);
        if (from.HasValue)
            query = query.Where(r => r.CreatedAt >= from);
        if (to.HasValue)
            query = query.Where(r => r.CreatedAt <= to);

        var reports = await query.OrderByDescending(r => r.CreatedAt).Take(500).ToListAsync();
        return reports.Select(ToSummary).ToList();
    }

    public async Task UpvoteAsync(Guid reportId, Guid userId)
    {
        var exists = await _db.Upvotes.AnyAsync(x => x.ReportId == reportId && x.UserId == userId);
        if (exists) return;

        _db.Upvotes.Add(new Upvote { ReportId = reportId, UserId = userId });
        await _db.SaveChangesAsync();
    }

    public async Task AssignAsync(Guid reportId, AssignReportRequest request, Guid actorUserId)
    {
        var report = await _db.Reports.FindAsync(reportId) ?? throw new InvalidOperationException("Report not found");
        var oldStatus = report.Status;

        report.DepartmentId = request.DepartmentId;
        report.AssignedStaffId = request.StaffId;
        report.Status = ReportStatus.Assigned;
        report.UpdatedAt = DateTime.UtcNow;
        if (!report.AcknowledgedAt.HasValue) report.AcknowledgedAt = DateTime.UtcNow;

        _db.StatusUpdates.Add(new StatusUpdate
        {
            ReportId = reportId,
            UpdatedByUserId = actorUserId,
            OldStatus = oldStatus,
            NewStatus = ReportStatus.Assigned,
            Note = "Phân công đơn vị xử lý",
            CreatedAt = DateTime.UtcNow
        });

        _db.AssignmentHistories.Add(new AssignmentHistory
        {
            ReportId = reportId,
            DepartmentId = request.DepartmentId,
            AssignedStaffId = request.StaffId,
            AssignedByUserId = actorUserId,
            AssignmentType = AssignmentType.Manual,
            AssignedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
    }

    public async Task UpdateStatusAsync(Guid reportId, UpdateReportStatusRequest request, Guid actorUserId)
    {
        var report = await _db.Reports.FindAsync(reportId) ?? throw new InvalidOperationException("Report not found");
        if (!Enum.TryParse<ReportStatus>(request.NewStatus, true, out var newStatus))
            throw new InvalidOperationException("Invalid status");

        var oldStatus = report.Status;
        report.Status = newStatus;
        report.UpdatedAt = DateTime.UtcNow;
        
        if (newStatus == ReportStatus.Resolved) 
            report.ResolvedAt = DateTime.UtcNow;
        else if (newStatus == ReportStatus.Closed)
            report.ClosedAt = DateTime.UtcNow;

        var statusUpdate = new StatusUpdate
        {
            ReportId = reportId,
            UpdatedByUserId = actorUserId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            Note = request.Note,
            CreatedAt = DateTime.UtcNow
        };

        if (request.ImageUrls != null)
        {
            foreach (var url in request.ImageUrls)
            {
                statusUpdate.Images.Add(new StatusUpdateImage
                {
                    ImageUrl = url,
                    OriginalFileName = Path.GetFileName(url),
                    ContentType = "image/jpeg",
                    FileSizeBytes = 0
                });
            }
        }

        _db.StatusUpdates.Add(statusUpdate);
        await _db.SaveChangesAsync();
    }

    private static ReportSummaryDto ToSummary(Report r) => new(
        r.Id, 
        r.Title, 
        r.Description,
        r.Address,
        r.Category?.Name ?? "", 
        r.Area?.Name ?? "",
        r.Status.ToString(), 
        r.Priority.ToString(), 
        r.Latitude, 
        r.Longitude,
        r.Upvotes.Count, 
        r.CreatedAt,
        r.DueAt,
        r.IsEscalated
    );

    private static double HaversineMeters(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000; // Earth radius in meters
        double dLat = ToRad(lat2 - lat1);
        double dLon = ToRad(lon2 - lon1);
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRad(double deg) => deg * Math.PI / 180;

    public async Task<List<CategoryDto>> GetActiveCategoriesAsync()
    {
        return await _db.Categories
            .Where(c => c.IsActive)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToListAsync();
    }

    public async Task<List<AreaDto>> GetActiveAreasAsync()
    {
        return await _db.Areas
            .Where(a => a.IsActive)
            .Select(a => new AreaDto(a.Id, a.Name, a.Code, a.ParentAreaId))
            .ToListAsync();
    }

    public async Task<List<DepartmentDto>> GetActiveDepartmentsAsync()
    {
        return await _db.Departments
            .Where(d => d.IsActive)
            .Select(d => new DepartmentDto(d.Id, d.Name, d.Description))
            .ToListAsync();
    }

    public async Task<List<ReportSummaryDto>> GetReportsForStaffAsync(int? departmentId)
    {
        var query = _db.Reports
            .Include(r => r.Category)
            .Include(r => r.Area)
            .Include(r => r.Upvotes)
            .AsQueryable();

        if (departmentId.HasValue)
        {
            query = query.Where(r => r.DepartmentId == departmentId.Value);
        }
        else
        {
            return new List<ReportSummaryDto>();
        }

        var reports = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
        return reports.Select(ToSummary).ToList();
    }

    public async Task<DashboardSummaryDto> GetAdminDashboardSummaryAsync()
    {
        var total = await _db.Reports.CountAsync();
        var @new = await _db.Reports.CountAsync(r => r.Status == ReportStatus.New);
        var assigned = await _db.Reports.CountAsync(r => r.Status == ReportStatus.Assigned);
        var inProgress = await _db.Reports.CountAsync(r => r.Status == ReportStatus.InProgress);
        var resolved = await _db.Reports.CountAsync(r => r.Status == ReportStatus.Resolved);
        var closed = await _db.Reports.CountAsync(r => r.Status == ReportStatus.Closed);
        var rejected = await _db.Reports.CountAsync(r => r.Status == ReportStatus.Rejected);

        var categoryStats = await _db.Reports
            .Include(r => r.Category)
            .GroupBy(r => r.Category!.Name)
            .Select(g => new CategoryReportCountDto(g.Key ?? "Chưa phân loại", g.Count()))
            .ToListAsync();

        return new DashboardSummaryDto(total, @new, assigned, inProgress, resolved, closed, rejected, categoryStats);
    }
}
