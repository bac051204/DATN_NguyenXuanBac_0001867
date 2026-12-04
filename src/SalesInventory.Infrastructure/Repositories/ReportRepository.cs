using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Persistence;

namespace SalesInventory.Infrastructure.Repositories;

/// <summary>
/// Aggregates run in SQL Server (SUM / COUNT / GROUP BY) with AsNoTracking. Other providers (SQLite in the test suite)
/// cannot SUM decimal columns; there the same filter runs in SQL and only the final sum happens in memory.
/// </summary>
public class ReportRepository(AppDbContext db) : IReportRepository
{
    private const int VietnamHours = 7;

    private IQueryable<SalesOrder> Completed(DateTime fromUtc, DateTime toUtc) =>
        db.SalesOrders.AsNoTracking()
            .Where(o => o.Status == SalesOrderStatus.Completed && o.CompletedAt >= fromUtc && o.CompletedAt < toUtc);

    public async Task<(decimal Revenue, int Orders)> GetRevenueTotalsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        var query = Completed(fromUtc, toUtc);
        if (!db.Database.IsSqlServer())
        {
            var totals = await query.Select(o => o.TotalAmount).ToListAsync(ct);
            return (totals.Sum(), totals.Count);
        }
        var result = await query
            .GroupBy(_ => 1)
            .Select(g => new { Revenue = g.Sum(o => o.TotalAmount), Orders = g.Count() })
            .FirstOrDefaultAsync(ct);
        return (result?.Revenue ?? 0, result?.Orders ?? 0);
    }

    public async Task<decimal> GetInventoryValueAsync(CancellationToken ct = default)
    {
        var query = db.Products.AsNoTracking().Where(p => p.StockQuantity > 0);
        if (!db.Database.IsSqlServer())
            return (await query.Select(p => new { p.StockQuantity, p.AverageCost }).ToListAsync(ct))
                .Sum(p => p.StockQuantity * p.AverageCost);
        return await query.SumAsync(p => p.StockQuantity * p.AverageCost, ct);
    }

    public async Task<List<RevenueByPeriodDto>> GetRevenueByMonthAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        var query = Completed(fromUtc, toUtc);
        List<(int Year, int Month, decimal Revenue, int Orders)> rows;
        if (!db.Database.IsSqlServer())
        {
            rows = (await query.Select(o => new { o.CompletedAt, o.TotalAmount }).ToListAsync(ct))
                .Select(o => (Local: o.CompletedAt!.Value.AddHours(VietnamHours), o.TotalAmount))
                .GroupBy(o => (o.Local.Year, o.Local.Month))
                .Select(g => (g.Key.Year, g.Key.Month, g.Sum(x => x.TotalAmount), g.Count()))
                .ToList();
        }
        else
        {
            // GROUP BY YEAR/MONTH of the Vietnam-time completion date, translated to SQL.
            rows = (await query
                    .GroupBy(o => new
                    {
                        o.CompletedAt!.Value.AddHours(VietnamHours).Year,
                        o.CompletedAt!.Value.AddHours(VietnamHours).Month
                    })
                    .Select(g => new { g.Key.Year, g.Key.Month, Revenue = g.Sum(o => o.TotalAmount), Orders = g.Count() })
                    .ToListAsync(ct))
                .Select(r => (r.Year, r.Month, r.Revenue, r.Orders))
                .ToList();
        }
        return rows.OrderBy(r => r.Year).ThenBy(r => r.Month)
            .Select(r => new RevenueByPeriodDto($"{r.Year:D4}-{r.Month:D2}", r.Revenue, r.Orders))
            .ToList();
    }

    public async Task<List<RevenueByDayDto>> GetRevenueByDayAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        var query = Completed(fromUtc, toUtc);
        List<(DateTime Day, decimal Revenue, int Orders)> rows;
        if (!db.Database.IsSqlServer())
        {
            rows = (await query.Select(o => new { o.CompletedAt, o.TotalAmount }).ToListAsync(ct))
                .GroupBy(o => o.CompletedAt!.Value.AddHours(VietnamHours).Date)
                .Select(g => (g.Key, g.Sum(x => x.TotalAmount), g.Count()))
                .ToList();
        }
        else
        {
            rows = (await query
                    .GroupBy(o => o.CompletedAt!.Value.AddHours(VietnamHours).Date)
                    .Select(g => new { Day = g.Key, Revenue = g.Sum(o => o.TotalAmount), Orders = g.Count() })
                    .ToListAsync(ct))
                .Select(r => (r.Day, r.Revenue, r.Orders))
                .ToList();
        }
        return rows.OrderBy(r => r.Day)
            .Select(r => new RevenueByDayDto(DateOnly.FromDateTime(r.Day), r.Orders, r.Revenue))
            .ToList();
    }
}
