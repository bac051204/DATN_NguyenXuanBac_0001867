using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Persistence;

namespace SalesInventory.Infrastructure.Repositories;

public class CustomerRepository(AppDbContext db) : Repository<Customer>(db), ICustomerRepository
{
    public async Task<(List<Customer> Items, int Total)> SearchAsync(
        string? search, int page, int pageSize, CancellationToken ct = default)
    {
        var query = Db.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            // LINQ is translated to a parameterized LIKE; no string concatenation into SQL.
            query = query.Where(c => c.FullName.Contains(term) || c.Phone.Contains(term));
        }
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(c => c.FullName).ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, total);
    }
}
