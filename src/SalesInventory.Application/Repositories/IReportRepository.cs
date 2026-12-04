using SalesInventory.Application.Dtos;

namespace SalesInventory.Application.Repositories;

/// <summary>Read-only aggregates computed in the database. Date ranges are UTC, end exclusive.</summary>
public interface IReportRepository
{
    Task<(decimal Revenue, int Orders)> GetRevenueTotalsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
    Task<decimal> GetInventoryValueAsync(CancellationToken ct = default);
    Task<List<RevenueByPeriodDto>> GetRevenueByMonthAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
    Task<List<RevenueByDayDto>> GetRevenueByDayAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);
}
