using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Repositories;

public interface IPurchaseOrderRepository : IRepository<PurchaseOrder>
{
    /// <summary>Order with supplier, items and item products. Tracked so the caller can modify it.</summary>
    Task<PurchaseOrder?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<List<PurchaseOrder>> GetAllWithDetailsAsync(CancellationToken ct = default);
}
