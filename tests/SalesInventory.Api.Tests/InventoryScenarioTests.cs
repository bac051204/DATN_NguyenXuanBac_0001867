using Microsoft.Extensions.Logging.Abstractions;
using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Infrastructure.Identity;
using SalesInventory.Infrastructure.Persistence;
using SalesInventory.Infrastructure.Repositories;

namespace SalesInventory.Api.Tests;

/// <summary>
/// Bài 55: the three core inventory scenarios at service level (Arrange-Act-Assert,
/// names Method_Condition_Expected). SQLite in-memory gives real transactions and constraints.
/// </summary>
public class InventoryScenarioTests : IDisposable
{
    private const string UserId = "test-user";
    private readonly TestDb _db = new();

    public InventoryScenarioTests()
    {
        // Purchase orders reference the creating user (FK to AspNetUsers).
        using var db = _db.CreateContext();
        db.Users.Add(new ApplicationUser { Id = UserId, UserName = "kho@test.local", Email = "kho@test.local" });
        db.Suppliers.Add(new Domain.Entities.Supplier { Code = "NCC-T", Name = "NCC thử", Phone = "0912345678", CreatedAt = DateTime.UtcNow });
        db.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private sealed class FixedUser : ICurrentUser
    {
        public string? UserId => InventoryScenarioTests.UserId;
    }

    private PurchaseOrderService NewPurchaseOrders()
    {
        var db = _db.CreateContext();
        return new PurchaseOrderService(new PurchaseOrderRepository(db), new Repository<Domain.Entities.Supplier>(db),
            new Repository<Domain.Entities.Product>(db),
            new StockLedger(new Repository<Domain.Entities.StockMovement>(db), new FixedUser(), TimeProvider.System),
            new UnitOfWork(db), new FixedUser(), TimeProvider.System, NullLogger<PurchaseOrderService>.Instance);
    }

    private Task<int> SupplierId()
    {
        using var db = _db.CreateContext();
        return Task.FromResult(db.Suppliers.Single().Id);
    }

    private Task<ProductDto> CreateProduct(int stock) =>
        _db.CreateProductService().CreateAsync(new CreateProductDto("SP-INV", "Sản phẩm kho", 1000, 2000, stock, 1));

    private async Task<int> Stock(int productId) => (await _db.CreateProductService().GetByIdAsync(productId)).StockQuantity;

    [Fact]
    public async Task ApprovePurchaseOrder_ImportN_StockIncreasesByN()
    {
        // Arrange
        var product = await CreateProduct(stock: 5);
        var order = await NewPurchaseOrders().CreateAsync(new CreatePurchaseOrderDto(await SupplierId(), null, null,
            [new CreatePurchaseOrderItemDto(product.Id, 12, 1500)]));
        Assert.Equal(5, await Stock(product.Id)); // Draft does not change stock

        // Act
        await NewPurchaseOrders().ApproveAsync(order.Id);

        // Assert
        Assert.Equal(5 + 12, await Stock(product.Id));
    }

    [Fact]
    public async Task CreateSalesOrder_SellM_StockDecreasesByM()
    {
        // Arrange
        var product = await CreateProduct(stock: 20);

        // Act
        await _db.CreateSalesOrderService().CreateAsync(new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, 7)]));

        // Assert
        Assert.Equal(20 - 7, await Stock(product.Id));
    }

    [Fact]
    public async Task CreateSalesOrder_SellMoreThanStock_ThrowsAndStockNeverNegative()
    {
        // Arrange
        var product = await CreateProduct(stock: 3);

        // Act
        var act = () => _db.CreateSalesOrderService().CreateAsync(new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, 4)]));

        // Assert
        await Assert.ThrowsAsync<InsufficientStockException>(act);
        Assert.Equal(3, await Stock(product.Id));
    }
}
