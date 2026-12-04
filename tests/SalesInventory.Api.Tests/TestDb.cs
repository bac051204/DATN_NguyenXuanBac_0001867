using Microsoft.Data.Sqlite;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SalesInventory.Application.Common;
using SalesInventory.Application.Mappings;
using SalesInventory.Application.Services;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Persistence;
using SalesInventory.Infrastructure.Repositories;

namespace SalesInventory.Api.Tests;

/// <summary>
/// SQLite in-memory: DB tồn tại khi connection còn mở, mỗi instance là một DB độc lập.
/// Schema tạo bằng EnsureCreated (gồm cả dữ liệu seed Category).
/// </summary>
public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public TestDb()
    {
        _connection.Open();
        using var db = CreateContext();
        db.Database.EnsureCreated();
    }

    public SqliteConnection Connection => _connection;

    public DbContextOptions<AppDbContext> Options =>
        new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

    /// <summary>Mỗi lần gọi tạo một context mới, giống một request riêng.</summary>
    public AppDbContext CreateContext() => new(Options);

    /// <summary>AutoMapper configured exactly like the API (same profile).</summary>
    public static readonly IMapper Mapper =
        new MapperConfiguration(cfg => cfg.AddProfile<AutoMapperProfile>(), NullLoggerFactory.Instance).CreateMapper();

    /// <summary>ProductService wired to real EF repositories over a fresh context.</summary>
    public ProductService CreateProductService() => NewProductService(CreateContext());

    public SalesOrderService CreateSalesOrderService(Func<AppDbContext, IStockLedger>? ledger = null)
    {
        var db = CreateContext();
        return new SalesOrderService(new SalesOrderRepository(db), new Repository<Product>(db), new Repository<Customer>(db),
            ledger?.Invoke(db) ?? NewLedger(db), new UnitOfWork(db), new NoUser(), TimeProvider.System,
            NullLogger<SalesOrderService>.Instance);
    }

    public static ProductService NewProductService(AppDbContext db) => new(
        new ProductRepository(db), new Repository<Category>(db), new Repository<StockMovement>(db),
        new Repository<PurchaseOrderItem>(db), new Repository<SalesOrderItem>(db),
        NewLedger(db), new UnitOfWork(db), Mapper);

    public static StockLedger NewLedger(AppDbContext db) =>
        new(new Repository<StockMovement>(db), new NoUser(), TimeProvider.System);

    private sealed class NoUser : ICurrentUser
    {
        public string? UserId => null;
    }

    public void Dispose() => _connection.Dispose();
}
