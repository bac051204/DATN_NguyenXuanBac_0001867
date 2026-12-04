using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Repositories;

public interface ISalesOrderRepository : IRepository<SalesOrder>
{
    /// <summary>Order with customer and items. Tracked so the caller can modify it.</summary>
    Task<SalesOrder?> GetWithDetailsAsync(int id, CancellationToken ct = default);

    /// <summary>Newest first, paged in SQL; createdByUserId = null means all staff.</summary>
    Task<(List<SalesOrder> Items, int Total)> GetPageAsync(string? createdByUserId, int page, int pageSize, CancellationToken ct = default);
}
