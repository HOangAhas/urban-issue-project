using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrbanIssue.Application.Interfaces;

namespace UrbanIssue.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IReportService _reportService;

    public AdminController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("dashboard/summary")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        var summary = await _reportService.GetAdminDashboardSummaryAsync();
        return Ok(summary);
    }
}
