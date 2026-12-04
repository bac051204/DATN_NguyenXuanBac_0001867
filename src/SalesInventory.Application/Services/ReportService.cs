using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;

namespace SalesInventory.Application.Services;

public interface IInvoicePdfGenerator
{
    byte[] Generate(InvoiceDocumentDto invoice);
}

public interface IRevenueExcelExporter
{
    byte[] Export(IReadOnlyList<RevenueByDayDto> rows, DateOnly from, DateOnly to);
}

public interface IReportService
{
    Task<DashboardSummaryDto> GetDashboardAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default);
    Task<List<RevenueByPeriodDto>> GetRevenueByMonthAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default);
    Task<List<RevenueByDayDto>> GetRevenueByDayAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default);
    Task<(byte[] Content, DateOnly From, DateOnly To)> ExportRevenueExcelAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default);
}

/// <summary>
/// Reports. Input dates are Vietnam calendar dates (inclusive); they are converted to a UTC range
/// [from 00:00 VN, to+1 00:00 VN) because all timestamps are stored in UTC.
/// </summary>
public class ReportService(
    IReportRepository reports,
    IProductRepository products,
    IRevenueExcelExporter excel,
    TimeProvider clock) : IReportService
{
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);
    private const int MaxRangeDays = 366 * 5;

    private DateOnly TodayVn => DateOnly.FromDateTime(clock.GetUtcNow().ToOffset(VietnamOffset).DateTime);

    public async Task<DashboardSummaryDto> GetDashboardAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        // Default: the last 30 days including today.
        var (f, t) = Normalize(from, to, TodayVn.AddDays(-29));
        var (fromUtc, toUtc) = ToUtc(f, t);
        var (revenue, orders) = await reports.GetRevenueTotalsAsync(fromUtc, toUtc, ct);
        var inventoryValue = Math.Round(await reports.GetInventoryValueAsync(ct), 2, MidpointRounding.AwayFromZero);
        var lowStock = await products.GetLowStockAsync(ct);
        return new DashboardSummaryDto(f, t, revenue, orders, inventoryValue, lowStock.Count, lowStock.Take(10).ToList());
    }

    public Task<List<RevenueByPeriodDto>> GetRevenueByMonthAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        // Default: the last 12 months, starting on the first day of the month 11 months ago.
        var today = TodayVn;
        var (f, t) = Normalize(from, to, new DateOnly(today.Year, today.Month, 1).AddMonths(-11));
        var (fromUtc, toUtc) = ToUtc(f, t);
        return reports.GetRevenueByMonthAsync(fromUtc, toUtc, ct);
    }

    public Task<List<RevenueByDayDto>> GetRevenueByDayAsync(DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        var (f, t) = Normalize(from, to, TodayVn.AddDays(-29));
        var (fromUtc, toUtc) = ToUtc(f, t);
        return reports.GetRevenueByDayAsync(fromUtc, toUtc, ct);
    }

    public async Task<(byte[] Content, DateOnly From, DateOnly To)> ExportRevenueExcelAsync(
        DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        var (f, t) = Normalize(from, to, TodayVn.AddDays(-29));
        var rows = await GetRevenueByDayAsync(f, t, ct);
        return (excel.Export(rows, f, t), f, t);
    }

    private (DateOnly From, DateOnly To) Normalize(DateOnly? from, DateOnly? to, DateOnly defaultFrom)
    {
        var t = to ?? TodayVn;
        var f = from ?? (to is null ? defaultFrom : t.AddDays(-29));
        if (f > t)
            throw new InvalidInputException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
        if (t.DayNumber - f.DayNumber > MaxRangeDays)
            throw new InvalidInputException("Khoảng thời gian báo cáo tối đa 5 năm.");
        return (f, t);
    }

    private static (DateTime FromUtc, DateTime ToUtc) ToUtc(DateOnly from, DateOnly to) =>
        (from.ToDateTime(TimeOnly.MinValue) - VietnamOffset, to.AddDays(1).ToDateTime(TimeOnly.MinValue) - VietnamOffset);
}

public interface IInvoiceService
{
    Task<(byte[] Content, string FileName)> GetInvoicePdfAsync(int salesOrderId, bool isAdmin, CancellationToken ct = default);
}

public class InvoiceService(ISalesOrderService orders, IInvoicePdfGenerator pdf, StoreSettings store) : IInvoiceService
{
    public async Task<(byte[] Content, string FileName)> GetInvoicePdfAsync(int salesOrderId, bool isAdmin, CancellationToken ct = default)
    {
        // Same permission rule as viewing the order (SalesStaff: own orders only).
        var o = await orders.GetByIdAsync(salesOrderId, isAdmin, ct);
        var doc = new InvoiceDocumentDto(store.Name, o.Code, o.OrderDate, o.CustomerName, o.Status, o.Items,
            o.Subtotal, o.DiscountAmount, o.TotalAmount);
        return (pdf.Generate(doc), $"invoice-{salesOrderId}.pdf");
    }
}

/// <summary>Store information printed on invoices (configuration section "Store").</summary>
public class StoreSettings
{
    public string Name { get; set; } = "Cửa hàng";
    public string? Address { get; set; }
    public string? Phone { get; set; }
}
