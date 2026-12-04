using System.Linq.Expressions;

namespace SalesInventory.Application.Repositories;

/// <summary>
/// Generic data-access abstraction. Declared in Application, implemented in Infrastructure (EF Core),
/// so application services never depend on DbContext directly.
/// </summary>
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync(CancellationToken ct = default);
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    /// <summary>Tracked entities matching the predicate, in ONE query (use instead of GetByIdAsync in a loop).</summary>
    Task<List<T>> ListAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Delete(T entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
