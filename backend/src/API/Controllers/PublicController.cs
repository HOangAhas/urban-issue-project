using Microsoft.AspNetCore.Mvc;
using UrbanIssue.Application.Interfaces;

namespace UrbanIssue.API.Controllers;

[ApiController]
[Route("api/public")]
public class PublicController : ControllerBase
{
    private readonly IReportService _reportService;

    public PublicController(IReportService reportService)
    {
        _reportService = reportService;
    }

    // API công khai (read-only) phục vụ bản đồ & minh bạch dữ liệu
    [HttpGet("reports")]
    public async Task<IActionResult> GetReports(
        [FromQuery] string? status, 
        [FromQuery] int? categoryId, 
        [FromQuery] int? areaId,
        [FromQuery] DateTime? from, 
        [FromQuery] DateTime? to)
    {
        var result = await _reportService.GetPublicReportsAsync(status, categoryId, areaId, from, to);
        return Ok(result);
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var result = await _reportService.GetActiveCategoriesAsync();
        return Ok(result);
    }

    [HttpGet("areas")]
    public async Task<IActionResult> GetAreas()
    {
        var result = await _reportService.GetActiveAreasAsync();
        return Ok(result);
    }

    [HttpGet("departments")]
    public async Task<IActionResult> GetDepartments()
    {
        var result = await _reportService.GetActiveDepartmentsAsync();
        return Ok(result);
    }
}
