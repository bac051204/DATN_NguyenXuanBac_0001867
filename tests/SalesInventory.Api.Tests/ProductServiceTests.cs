using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Api.Tests;

public class ProductServiceTests : IDisposable
{
    private const int CategoryId = 1;
    private readonly TestDb _db = new();

    public void Dispose() => _db.Dispose();

    private ProductService NewService() => _db.CreateProductService();

    private Task<ProductDto> Create(string sku, int stock = 10) =>
        NewService().CreateAsync(new CreateProductDto(sku, $"Sản phẩm {sku}", 3000, 5000, stock, CategoryId));

    [Fact]
    public void AutoMapperConfiguration_IsValid() =>
        TestDb.Mapper.ConfigurationProvider.AssertConfigurationIsValid();

    [Fact]
    public async Task Create_PersistsProduct_AndWritesOpeningBalance()
    {
        var product = await Create("SP001", stock: 7);

        var fetched = await NewService().GetByIdAsync(product.Id);
        Assert.Equal(("SP001", CategoryId, "Cái", true, 7), (fetched.Sku, fetched.CategoryId, fetched.Unit, fetched.IsActive, fetched.StockQuantity));
        using var db = _db.CreateContext();
        var move = Assert.Single(db.StockMovements.Where(m => m.ProductId == product.Id));
        Assert.Equal((StockMovementType.Adjustment, 7, 7, StockMovementReasons.OpeningBalance),
            (move.MovementType, move.Quantity, move.QuantityAfter, move.Reason));
        Assert.Equal(3000m, db.Products.Single(p => p.Id == product.Id).AverageCost);
    }

    [Fact]
    public async Task Create_ZeroStock_WritesNoMovement()
    {
        var product = await Create("SP001", stock: 0);

        using var db = _db.CreateContext();
        Assert.Empty(db.StockMovements.Where(m => m.ProductId == product.Id));
    }

    [Fact]
    public async Task Create_DuplicateSkuIgnoringCase_Throws()
    {
        await Create("SP001");

        await Assert.ThrowsAsync<BusinessRuleException>(() => Create("sp001"));
    }

    [Fact]
    public async Task Create_UnknownCategory_Throws()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            NewService().CreateAsync(new CreateProductDto("SP001", "Bút bi", 0, 5000, 10, 999)));
    }

    [Fact]
    public async Task Update_ChangesCatalogueFieldsButNotSkuOrStock()
    {
        var product = await Create("SP001", stock: 10);

        await NewService().UpdateAsync(product.Id, new UpdateProductDto("Bút mực", 4000, 7000, 2, "Mực xanh", "Hộp", false));

        var fetched = await NewService().GetByIdAsync(product.Id);
        Assert.Equal(("SP001", "Bút mực", 7000m, 10, 2, "Đồ gia dụng", "Hộp", false),
            (fetched.Sku, fetched.Name, fetched.SalePrice, fetched.StockQuantity, fetched.CategoryId,
             fetched.CategoryName, fetched.Unit, fetched.IsActive));
    }

    [Fact]
    public async Task Delete_ProductWithoutHistory_RemovesProduct()
    {
        var product = await Create("SP001", stock: 0);

        await NewService().DeleteAsync(product.Id);

        await Assert.ThrowsAsync<NotFoundException>(() => NewService().GetByIdAsync(product.Id));
    }

    [Fact]
    public async Task Delete_ProductWithStockHistory_Throws()
    {
        var product = await Create("SP001", stock: 1);

        await Assert.ThrowsAsync<BusinessRuleException>(() => NewService().DeleteAsync(product.Id));
    }

    [Fact]
    public async Task Delete_ProductInOrder_Throws()
    {
        var product = await Create("SP001");
        await _db.CreateSalesOrderService()
            .CreateAsync(new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, 1)]));

        await Assert.ThrowsAsync<BusinessRuleException>(() => NewService().DeleteAsync(product.Id));
    }

    [Fact]
    public async Task AdjustStock_WritesAdjustmentWithReason()
    {
        var product = await Create("SP001", stock: 2);

        var after = await NewService().AdjustStockAsync(product.Id, 3, "Kiểm kê thừa");

        Assert.Equal(5, after.StockQuantity);
        using var db = _db.CreateContext();
        var last = db.StockMovements.Where(m => m.ProductId == product.Id).OrderBy(m => m.Id).Last();
        Assert.Equal((3, 5, "Kiểm kê thừa"), (last.Quantity, last.QuantityAfter, last.Reason));
    }

    [Fact]
    public async Task AdjustStock_BelowZero_ThrowsAndKeepsQuantity()
    {
        var product = await Create("SP001", stock: 2);

        await Assert.ThrowsAsync<BusinessRuleException>(() => NewService().AdjustStockAsync(product.Id, -3, "Hỏng"));
        Assert.Equal(2, (await NewService().GetByIdAsync(product.Id)).StockQuantity);
    }

    [Fact]
    public async Task GetLowStock_OnlyActiveAtOrBelowReorderLevel_MostShortFirst()
    {
        await CreateWithLevel("A", stock: 2, level: 5);   // shortage 3
        await CreateWithLevel("B", stock: 5, level: 5);   // shortage 0, still listed (<=)
        await CreateWithLevel("C", stock: 50, level: 5);  // above level
        await CreateWithLevel("D", stock: 0, level: 0);   // no level set
        await CreateWithLevel("E", stock: 0, level: 10);  // shortage 10
        var inactive = await CreateWithLevel("F", stock: 0, level: 20);
        await NewService().UpdateAsync(inactive.Id, new UpdateProductDto("F", 3000, 5000, CategoryId, IsActive: false, ReorderLevel: 20));

        var low = await NewService().GetLowStockAsync();

        Assert.Equal(new[] { ("E", 10), ("A", 3), ("B", 0) }, low.Select(p => (p.Sku, p.Shortage)));
    }

    private Task<ProductDto> CreateWithLevel(string sku, int stock, int level) =>
        NewService().CreateAsync(new CreateProductDto(sku, $"Sản phẩm {sku}", 3000, 5000, stock, CategoryId, ReorderLevel: level));
}
