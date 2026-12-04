using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Repositories;

public interface ICustomerRepository : IRepository<Customer>
{
    /// <summary>Filters by name or phone (FR-21) and pages in SQL.</summary>
    Task<(List<Customer> Items, int Total)> SearchAsync(string? search, int page, int pageSize, CancellationToken ct = default);
}
