using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Persistence;

namespace SalesInventory.Api.Tests;

/// <summary>Unit tests of the sales use case against SQLite (real transactions, no HTTP).</summary>
public class SalesOrderServiceTests : IDisposable
{
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private SalesOrderService NewOrders() => _db.CreateSalesOrderService();

    private Task<ProductDto> CreateProduct(string sku, decimal price, int stock, int reorderLevel = 0) =>
        _db.CreateProductService().CreateAsync(new CreateProductDto(sku, sku, price / 2, price, stock, 1, ReorderLevel: reorderLevel));

    private async Task<int> Stock(int productId) =>
        (await _db.CreateProductService().GetByIdAsync(productId)).StockQuantity;

    private static CreateSalesOrderDto Order(decimal discount, params (int ProductId, int Quantity)[] lines) =>
        new(null, discount, null, lines.Select(l => new CreateSalesOrderItemDto(l.ProductId, l.Quantity)).ToList());

    [Fact]
    public async Task Create_DeductsStock_ComputesTotals_WritesSaleMovements()
    {
        var pen = await CreateProduct("SP001", 5000, 10);
        var book = await CreateProduct("SP002", 12000, 5);

        var result = await NewOrders().CreateAsync(Order(4000, (pen.Id, 3), (book.Id, 2)));

        var order = result.Order;
        Assert.Equal(("Completed", "Khách lẻ"), (order.Status, order.CustomerName));
        Assert.Matches(@"^HD-\d{8}-0001$", order.Code);
        Assert.Equal((39000m, 4000m, 35000m), (order.Subtotal, order.DiscountAmount, order.TotalAmount));
        Assert.Equal(7, await Stock(pen.Id));
        Assert.Equal(3, await Stock(book.Id));

        using var db = _db.CreateContext();
        var sales = db.StockMovements.Where(m => m.MovementType == StockMovementType.Sale).OrderBy(m => m.Id).ToList();
        Assert.Equal(new[] { (pen.Id, -3, 7), (book.Id, -2, 3) }, sales.Select(m => (m.ProductId, m.Quantity, m.QuantityAfter)));
        Assert.All(sales, m => Assert.Equal((StockReferenceTypes.SalesOrder, (int?)order.Id), (m.ReferenceType, m.ReferenceId)));
        Assert.Equal(2500m, db.SalesOrderItems.Single(i => i.ProductId == pen.Id).UnitCost); // average cost snapshot
    }

    [Fact]
    public async Task Create_DuplicateLines_AreMergedForStockCheck()
    {
        var pen = await CreateProduct("SP001", 5000, 5);

        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() => NewOrders().CreateAsync(Order(0, (pen.Id, 3), (pen.Id, 3))));

        Assert.Equal((6, 5), (ex.Shortages[0].Requested, ex.Shortages[0].Available));
        Assert.Equal(5, await Stock(pen.Id));
    }

    // Bài 36 Prompt 2: three lines, the last one over stock -> nothing is written at all.
    [Fact]
    public async Task Create_LastOfThreeLinesOverStock_ThrowsAndLeavesDatabaseClean()
    {
        var a = await CreateProduct("A01", 1000, 10);
        var b = await CreateProduct("B01", 1000, 10);
        var c = await CreateProduct("C01", 1000, 1);

        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() =>
            NewOrders().CreateAsync(Order(0, (a.Id, 2), (b.Id, 3), (c.Id, 5))));

        Assert.Equal("C01", Assert.Single(ex.Shortages).ProductName);
        Assert.Equal((10, 10, 1), (await Stock(a.Id), await Stock(b.Id), await Stock(c.Id)));
        using var db = _db.CreateContext();
        Assert.Empty(db.SalesOrders);
        Assert.Empty(db.SalesOrderItems);
        Assert.Empty(db.StockMovements.Where(m => m.MovementType == StockMovementType.Sale));
    }

    [Fact]
    public async Task Create_ReportsEveryShortLine()
    {
        var a = await CreateProduct("A01", 1000, 1);
        var b = await CreateProduct("B01", 1000, 2);

        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() => NewOrders().CreateAsync(Order(0, (a.Id, 3), (b.Id, 4))));

        Assert.Equal(2, ex.Shortages.Count);
    }

    // FR-BAN-14: a failure in the middle (writing the 2nd movement) rolls everything back.
    [Fact]
    public async Task Create_FailureWhileWritingMovements_RollsBackOrderAndStock()
    {
        var a = await CreateProduct("A01", 1000, 10);
        var b = await CreateProduct("B01", 1000, 10);
        var c = await CreateProduct("C01", 1000, 10);
        var service = _db.CreateSalesOrderService(db => new FailingLedger(TestDb.NewLedger(db), failOnCall: 2));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(Order(0, (a.Id, 1), (b.Id, 1), (c.Id, 1))));

        Assert.Equal((10, 10, 10), (await Stock(a.Id), await Stock(b.Id), await Stock(c.Id)));
        using var db = _db.CreateContext();
        Assert.Empty(db.SalesOrders);
        Assert.Empty(db.StockMovements.Where(m => m.MovementType == StockMovementType.Sale));
    }

    [Fact]
    public async Task Create_DiscountAboveSubtotal_Throws()
    {
        var pen = await CreateProduct("SP001", 5000, 10);

        await Assert.ThrowsAsync<InvalidInputException>(() => NewOrders().CreateAsync(Order(6000, (pen.Id, 1))));
        Assert.Equal(10, await Stock(pen.Id));
    }

    [Fact]
    public async Task Create_StockAtOrBelowReorderLevel_ReturnsWarningButSells()
    {
        var pen = await CreateProduct("SP001", 5000, 12, reorderLevel: 10);

        var result = await NewOrders().CreateAsync(Order(0, (pen.Id, 2)));

        var warning = Assert.Single(result.LowStockWarnings);
        Assert.Equal((pen.Id, 10, 10), (warning.ProductId, warning.StockQuantity, warning.ReorderLevel));
        Assert.Equal(10, await Stock(pen.Id));
    }

    [Fact]
    public async Task Create_UnknownProduct_Throws()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => NewOrders().CreateAsync(Order(0, (42, 1))));
    }

    [Fact]
    public async Task Cancel_RestoresStockWithCancelSale_AndCannotCancelTwice()
    {
        var pen = await CreateProduct("SP001", 5000, 10);
        var order = (await NewOrders().CreateAsync(Order(0, (pen.Id, 4)))).Order;

        var cancelled = await NewOrders().CancelAsync(order.Id, new CancelSalesOrderDto("Khách trả hàng"));

        Assert.Equal(("Cancelled", "Khách trả hàng"), (cancelled.Status, cancelled.CancelReason));
        Assert.Equal(10, await Stock(pen.Id));
        using (var db = _db.CreateContext())
        {
            var last = db.StockMovements.OrderBy(m => m.Id).Last();
            Assert.Equal((StockMovementType.Adjustment, 4, StockMovementReasons.CancelSale), (last.MovementType, last.Quantity, last.Reason));
        }
        await Assert.ThrowsAsync<BusinessRuleException>(() => NewOrders().CancelAsync(order.Id, new CancelSalesOrderDto("Lần hai")));
    }

    /// <summary>Delegates to the real ledger but throws on the N-th call, to simulate a mid-transaction failure.</summary>
    private sealed class FailingLedger(IStockLedger inner, int failOnCall) : IStockLedger
    {
        private int _calls;

        public Task<StockMovement> RecordAsync(Product product, StockMovementType type, int quantity, string referenceType,
            int? referenceId, string? reason = null, decimal? unitCost = null, CancellationToken ct = default) =>
            ++_calls == failOnCall
                ? throw new InvalidOperationException("Simulated failure while writing a stock movement.")
                : inner.RecordAsync(product, type, quantity, referenceType, referenceId, reason, unitCost, ct);
    }
}
