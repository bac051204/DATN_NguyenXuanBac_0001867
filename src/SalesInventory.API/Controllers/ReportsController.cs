using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Domain;

namespace SalesInventory.Api.Controllers;

/// <summary>Dashboard and revenue reports. Admin only: they expose revenue and cost-based values (FR-15).</summary>
[ApiController]
[Authorize(Roles = AppRoles.Admin)]
public class ReportsController(IReportService reports) : ControllerBase
{
    /// <summary>KPI summary: revenue and order count (Completed orders), inventory value at average cost, low-stock count.
    /// Dates are Vietnam calendar dates; default is the last 30 days.</summary>
    [HttpGet("api/dashboard/summary")]
    public Task<DashboardSummaryDto> Dashboard([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        reports.GetDashboardAsync(from, to, ct);

    /// <summary>Revenue grouped by month (yyyy-MM), ascending; default is the last 12 months.</summary>
    [HttpGet("api/reports/revenue")]
    public Task<List<RevenueByPeriodDto>> RevenueByMonth([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        reports.GetRevenueByMonthAsync(from, to, ct);

    /// <summary>Revenue per day; default is the last 30 days.</summary>
    [HttpGet("api/reports/revenue/daily")]
    public Task<List<RevenueByDayDto>> RevenueByDay([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        reports.GetRevenueByDayAsync(from, to, ct);

    /// <summary>Daily revenue as an Excel file (revenue-report.xlsx).</summary>
    [HttpGet("api/reports/revenue/excel")]
    public async Task<IActionResult> RevenueExcel([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
    {
        var (content, _, _) = await reports.ExportRevenueExcelAsync(from, to, ct);
        return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "revenue-report.xlsx");
    }
}
