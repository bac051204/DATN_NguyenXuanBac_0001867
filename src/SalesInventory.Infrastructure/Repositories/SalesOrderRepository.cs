using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Persistence;

namespace SalesInventory.Infrastructure.Repositories;

public class SalesOrderRepository(AppDbContext db) : Repository<SalesOrder>(db), ISalesOrderRepository
{
    public Task<SalesOrder?> GetWithDetailsAsync(int id, CancellationToken ct = default) =>
        Db.SalesOrders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<(List<SalesOrder> Items, int Total)> GetPageAsync(
        string? createdByUserId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = Db.SalesOrders.AsNoTracking();
        if (createdByUserId is not null)
            query = query.Where(o => o.CreatedByUserId == createdByUserId);
        var total = await query.CountAsync(ct);
        var items = await query
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .OrderByDescending(o => o.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .AsSplitQuery()
            .ToListAsync(ct);
        return (items, total);
    }
}
