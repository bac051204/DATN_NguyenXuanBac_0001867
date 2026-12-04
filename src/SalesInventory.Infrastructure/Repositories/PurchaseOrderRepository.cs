using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Persistence;

namespace SalesInventory.Infrastructure.Repositories;

public class PurchaseOrderRepository(AppDbContext db) : Repository<PurchaseOrder>(db), IPurchaseOrderRepository
{
    public Task<PurchaseOrder?> GetWithDetailsAsync(int id, CancellationToken ct = default) =>
        Db.PurchaseOrders
            .Include(p => p.Supplier)
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    // One query with joins (no N+1); read-only.
    public Task<List<PurchaseOrder>> GetAllWithDetailsAsync(CancellationToken ct = default) =>
        Db.PurchaseOrders.AsNoTracking()
            .Include(p => p.Supplier)
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .OrderByDescending(p => p.Id)
            .AsSplitQuery()
            .ToListAsync(ct);
}
