using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Repositories;
using SalesInventory.Infrastructure.Persistence;

namespace SalesInventory.Infrastructure.Repositories;

/// <summary>EF Core implementation of <see cref="IRepository{T}"/> backed by a DbSet.</summary>
public class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    protected AppDbContext Db { get; } = db;
    private readonly DbSet<T> _set = db.Set<T>();

    // Read-only list: no tracking needed.
    public Task<List<T>> GetAllAsync(CancellationToken ct = default) =>
        _set.AsNoTracking().ToListAsync(ct);

    // Tracked, so the caller can modify the entity and call SaveChangesAsync.
    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _set.FindAsync([id], ct);

    public Task<List<T>> ListAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        _set.Where(predicate).ToListAsync(ct);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        _set.AnyAsync(predicate, ct);

    public Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        _set.CountAsync(predicate, ct);

    public async Task AddAsync(T entity, CancellationToken ct = default) =>
        await _set.AddAsync(entity, ct);

    public void Update(T entity) => _set.Update(entity);

    public void Delete(T entity) => _set.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => Db.SaveChangesAsync(ct);
}
