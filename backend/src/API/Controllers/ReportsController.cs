using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanIssue.Application.DTOs;
using UrbanIssue.Application.Interfaces;

namespace UrbanIssue.API.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    private Guid CurrentUserId =>
        Guid.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;

    private int? CurrentUserDepartmentId =>
        int.TryParse(User.FindFirst("departmentId")?.Value, out var deptId) ? deptId : null;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllReports()
    {
        var result = await _reportService.GetPublicReportsAsync(null, null, null, null, null);
        return Ok(result);
    }

    [HttpGet("assigned")]
    [Authorize(Roles = "Admin,DepartmentStaff")]
    public async Task<IActionResult> GetAssignedReports()
    {
        var result = await _reportService.GetReportsForStaffAsync(CurrentUserDepartmentId);
        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateReportRequest request)
    {
        var id = await _reportService.CreateReportAsync(CurrentUserId, request);
        return CreatedAtAction(nameof(Create), new { id }, new { id });
    }

    [HttpGet("nearby-duplicates")]
    public async Task<IActionResult> GetNearbyDuplicates(
        [FromQuery] decimal lat, [FromQuery] decimal lng, [FromQuery] int categoryId)
    {
        var result = await _reportService.GetNearbyDuplicatesAsync(lat, lng, categoryId);
        return Ok(result);
    }

    [HttpPost("{id:guid}/upvote")]
    [Authorize]
    public async Task<IActionResult> Upvote(Guid id)
    {
        await _reportService.UpvoteAsync(id, CurrentUserId);
        return NoContent();
    }

    [HttpPut("{id:guid}/assign")]
    [Authorize(Roles = "Admin,DepartmentStaff")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignReportRequest request)
    {
        await _reportService.AssignAsync(id, request, CurrentUserId);
        return NoContent();
    }

    [HttpPut("{id:guid}/status")]
    [Authorize(Roles = "Admin,DepartmentStaff")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateReportStatusRequest request)
    {
        await _reportService.UpdateStatusAsync(id, request, CurrentUserId);
        return NoContent();
    }
}
