namespace SalesInventory.Application.Common;

/// <summary>Explicit database transaction, for use cases that span several SaveChanges calls.</summary>
public interface ITransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);
}

/// <summary>Saves all pending changes of the current request's repositories as one unit.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<ITransaction> BeginTransactionAsync(CancellationToken ct = default);
}

/// <summary>The authenticated user of the current request (null outside HTTP, e.g. in unit tests).</summary>
public interface ICurrentUser
{
    string? UserId { get; }
}
