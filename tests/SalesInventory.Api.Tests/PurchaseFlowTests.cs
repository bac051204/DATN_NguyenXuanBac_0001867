using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Dtos;
using SalesInventory.Domain;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Api.Tests;

/// <summary>Week 5: suppliers, purchase orders, approval -> stock + StockMovement, error responses.</summary>
public class PurchaseFlowTests : IDisposable
{
    private readonly TestApi _api = new();
    private readonly HttpClient _admin;

    public PurchaseFlowTests() => _admin = _api.AsAdminAsync().GetAwaiter().GetResult();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task SupplierCrud_AndDuplicateCode409()
    {
        var supplier = await CreateSupplier("NCC100");
        Assert.True(supplier.IsActive);

        var dup = await _admin.PostAsJsonAsync("/api/suppliers", NewSupplier("NCC100"));
        Assert.Equal(HttpStatusCode.Conflict, dup.StatusCode);

        var update = await _admin.PutAsJsonAsync($"/api/suppliers/{supplier.Id}",
            new UpdateSupplierDto("NCC100", "Đổi tên", null, "0912345678", null, null, false));
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        Assert.False((await _admin.GetFromJsonAsync<SupplierDto>($"/api/suppliers/{supplier.Id}", TestApi.Json))!.IsActive);

        Assert.Equal(HttpStatusCode.NoContent, (await _admin.DeleteAsync($"/api/suppliers/{supplier.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _admin.GetAsync($"/api/suppliers/{supplier.Id}")).StatusCode);
    }

    [Theory]
    [InlineData("", "0912345678", null)]
    [InlineData("NCC1", "123", null)]
    [InlineData("NCC1", "0912345678", "not-an-email")]
    public async Task CreateSupplier_InvalidInput_Returns400(string code, string phone, string? email)
    {
        var response = await _admin.PostAsJsonAsync("/api/suppliers",
            new CreateSupplierDto(code, "Tên", null, phone, email, null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Suppliers_SalesStaff403()
    {
        var sales = await _api.AsRoleAsync(AppRoles.SalesStaff);

        Assert.Equal(HttpStatusCode.Forbidden, (await sales.GetAsync("/api/suppliers")).StatusCode);
    }

    [Fact]
    public async Task CreateProduct_SalePriceBelowPurchasePrice_Returns400WithFieldError()
    {
        var response = await _admin.PostAsJsonAsync("/api/products", new CreateProductDto("SP-1", "Bút", 6000, 5000, 0, 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("SalePrice", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CreatePurchaseOrder_IsDraft_ComputesTotals_DoesNotTouchStock()
    {
        var supplier = await CreateSupplier("NCC200");
        var p1 = await CreateProduct("SP-A", stock: 5);
        var p2 = await CreateProduct("SP-B", stock: 0);

        var order = await CreateOrder(supplier.Id, (p1.Id, 10, 1000m), (p2.Id, 3, 2500m), (p1.Id, 2, 1000m));

        Assert.Equal("Draft", order.Status);
        Assert.Matches(@"^PN-\d{8}-0001$", order.Code);
        Assert.Equal(2, order.Items.Count); // duplicate product lines merged
        Assert.Equal(12 * 1000m + 3 * 2500m, order.TotalAmount);
        Assert.Equal(5, await Stock(p1.Id));
        Assert.Equal(0, await Stock(p2.Id));
        Assert.Equal(1, await MovementCount(p1.Id)); // only the opening balance
    }

    [Fact]
    public async Task Approve_AddsStock_WritesImportMovements_RecalculatesAverageCost()
    {
        var supplier = await CreateSupplier("NCC300");
        var product = await CreateProduct("SP-C", stock: 10); // opening cost 1000
        var order = await CreateOrder(supplier.Id, (product.Id, 10, 2000m));

        var approve = await _admin.PostAsync($"/api/purchase-orders/{order.Id}/approve", null);

        Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        Assert.Equal("Approved", (await approve.Content.ReadFromJsonAsync<PurchaseOrderDto>(TestApi.Json))!.Status);
        Assert.Equal(20, await Stock(product.Id));
        using var db = _api.Db.CreateContext();
        var import = db.StockMovements.Single(m => m.ProductId == product.Id && m.MovementType == StockMovementType.Import);
        Assert.Equal((10, 20, StockReferenceTypes.PurchaseOrder, (int?)order.Id), (import.Quantity, import.QuantityAfter, import.ReferenceType, import.ReferenceId));
        Assert.NotNull(import.CreatedByUserId);
        Assert.Equal(1500m, db.Products.Single(p => p.Id == product.Id).AverageCost); // (10*1000 + 10*2000) / 20
        AssertLedgerMatchesCache(db);
    }

    [Fact]
    public async Task ApproveTwice_Returns409_AndStockAddedOnce()
    {
        var supplier = await CreateSupplier("NCC400");
        var product = await CreateProduct("SP-D", stock: 0);
        var order = await CreateOrder(supplier.Id, (product.Id, 4, 1000m));

        await _admin.PostAsync($"/api/purchase-orders/{order.Id}/approve", null);
        var again = await _admin.PostAsync($"/api/purchase-orders/{order.Id}/approve", null);

        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("application/problem+json", again.Content.Headers.ContentType?.MediaType);
        Assert.Equal(4, await Stock(product.Id));
    }

    [Fact]
    public async Task UpdateApprovedOrder_Returns409()
    {
        var supplier = await CreateSupplier("NCC450");
        var product = await CreateProduct("SP-D2", stock: 0);
        var order = await CreateOrder(supplier.Id, (product.Id, 4, 1000m));
        await _admin.PostAsync($"/api/purchase-orders/{order.Id}/approve", null);

        var update = await _admin.PutAsJsonAsync($"/api/purchase-orders/{order.Id}",
            new UpdatePurchaseOrderDto(supplier.Id, null, null, [new CreatePurchaseOrderItemDto(product.Id, 1, 1)]));

        Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
    }

    [Fact]
    public async Task CancelApproved_AdminReversesStock_WarehouseManager403()
    {
        var supplier = await CreateSupplier("NCC500");
        var product = await CreateProduct("SP-E", stock: 0);
        var order = await CreateOrder(supplier.Id, (product.Id, 6, 1000m));
        var warehouse = await _api.AsRoleAsync(AppRoles.WarehouseManager);
        await warehouse.PostAsync($"/api/purchase-orders/{order.Id}/approve", null);

        Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.PostAsync($"/api/purchase-orders/{order.Id}/cancel", null)).StatusCode);
        Assert.Equal(6, await Stock(product.Id));

        var cancel = await _admin.PostAsync($"/api/purchase-orders/{order.Id}/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(0, await Stock(product.Id));
        using var db = _api.Db.CreateContext();
        var reversal = db.StockMovements.Where(m => m.ProductId == product.Id).OrderBy(m => m.Id).Last();
        Assert.Equal((StockMovementType.Adjustment, -6, StockMovementReasons.CancelImport), (reversal.MovementType, reversal.Quantity, reversal.Reason));
        AssertLedgerMatchesCache(db);
    }

    [Fact]
    public async Task CancelApproved_RestoresAverageCost()
    {
        var supplier = await CreateSupplier("NCC550");
        var product = await CreateProduct("SP-E2", stock: 10); // opening cost 1000
        var order = await CreateOrder(supplier.Id, (product.Id, 10, 2000m));
        await _admin.PostAsync($"/api/purchase-orders/{order.Id}/approve", null);

        var cancel = await _admin.PostAsync($"/api/purchase-orders/{order.Id}/cancel", null);

        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        using var db = _api.Db.CreateContext();
        var saved = db.Products.Single(p => p.Id == product.Id);
        Assert.Equal((10, 1000m), (saved.StockQuantity, saved.AverageCost)); // (20*1500 - 10*2000) / 10
        AssertLedgerMatchesCache(db);
    }

    [Fact]
    public async Task CancelApproved_StockAlreadySold_Returns409()
    {
        var supplier = await CreateSupplier("NCC600");
        var product = await CreateProduct("SP-F", stock: 0);
        var order = await CreateOrder(supplier.Id, (product.Id, 5, 1000m));
        await _admin.PostAsync($"/api/purchase-orders/{order.Id}/approve", null);
        await _admin.PostAsJsonAsync("/api/sales-orders", new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, 2)]));

        var cancel = await _admin.PostAsync($"/api/purchase-orders/{order.Id}/cancel", null);

        Assert.Equal(HttpStatusCode.Conflict, cancel.StatusCode);
        Assert.Equal(3, await Stock(product.Id));
    }

    [Fact]
    public async Task CreatePurchaseOrder_UnknownSupplier_Returns404ProblemDetailsWithTraceId()
    {
        var product = await CreateProduct("SP-G", stock: 0);

        var response = await _admin.PostAsJsonAsync("/api/purchase-orders",
            new CreatePurchaseOrderDto(999, null, null, [new CreatePurchaseOrderItemDto(product.Id, 1, 1)]));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(404, body.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("Không tìm thấy nhà cung cấp 999.", body.RootElement.GetProperty("title").GetString());
        Assert.False(string.IsNullOrEmpty(body.RootElement.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task CreatePurchaseOrder_InactiveSupplier_Returns409()
    {
        var supplier = await CreateSupplier("NCC700");
        await _admin.PutAsJsonAsync($"/api/suppliers/{supplier.Id}",
            new UpdateSupplierDto("NCC700", "Ngừng", null, "0912345678", null, null, false));
        var product = await CreateProduct("SP-H", stock: 0);

        var response = await _admin.PostAsJsonAsync("/api/purchase-orders",
            new CreatePurchaseOrderDto(supplier.Id, null, null, [new CreatePurchaseOrderItemDto(product.Id, 1, 1)]));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData(0, 1000)]
    [InlineData(1, -1)]
    public async Task CreatePurchaseOrder_InvalidLine_Returns400(int quantity, decimal unitCost)
    {
        var supplier = await CreateSupplier("NCC800");
        var product = await CreateProduct("SP-I", stock: 0);

        var response = await _admin.PostAsJsonAsync("/api/purchase-orders",
            new CreatePurchaseOrderDto(supplier.Id, null, null, [new CreatePurchaseOrderItemDto(product.Id, quantity, unitCost)]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreatePurchaseOrder_NoLines_Returns400()
    {
        var supplier = await CreateSupplier("NCC900");

        var response = await _admin.PostAsJsonAsync("/api/purchase-orders", new CreatePurchaseOrderDto(supplier.Id, null, null, []));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DeleteSupplier_WithPurchaseOrder_Returns409()
    {
        var supplier = await CreateSupplier("NCC950");
        var product = await CreateProduct("SP-J", stock: 0);
        await CreateOrder(supplier.Id, (product.Id, 1, 1m));

        Assert.Equal(HttpStatusCode.Conflict, (await _admin.DeleteAsync($"/api/suppliers/{supplier.Id}")).StatusCode);
    }

    // B1 + B2 from database-design.md 4.3: cache == SUM(ledger) == last QuantityAfter.
    private static void AssertLedgerMatchesCache(Infrastructure.Persistence.AppDbContext db)
    {
        foreach (var p in db.Products.AsNoTracking().ToList())
        {
            var moves = db.StockMovements.Where(m => m.ProductId == p.Id).OrderBy(m => m.Id).ToList();
            Assert.Equal(p.StockQuantity, moves.Sum(m => m.Quantity));
            Assert.Equal(p.StockQuantity, moves.LastOrDefault()?.QuantityAfter ?? 0);
        }
    }

    private static CreateSupplierDto NewSupplier(string code) =>
        new(code, $"Nhà cung cấp {code}", "Anh Minh", "0912345678", "ncc@example.com", "Hà Nội");

    private async Task<SupplierDto> CreateSupplier(string code)
    {
        var response = await _admin.PostAsJsonAsync("/api/suppliers", NewSupplier(code));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<SupplierDto>(TestApi.Json))!;
    }

    private async Task<ProductDto> CreateProduct(string sku, int stock)
    {
        var response = await _admin.PostAsJsonAsync("/api/products", new CreateProductDto(sku, $"Sản phẩm {sku}", 1000, 1500, stock, 1));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProductDto>(TestApi.Json))!;
    }

    private async Task<PurchaseOrderDto> CreateOrder(int supplierId, params (int ProductId, int Quantity, decimal UnitCost)[] lines)
    {
        var response = await _admin.PostAsJsonAsync("/api/purchase-orders", new CreatePurchaseOrderDto(supplierId, null, "Ghi chú",
            lines.Select(l => new CreatePurchaseOrderItemDto(l.ProductId, l.Quantity, l.UnitCost)).ToList()));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<PurchaseOrderDto>(TestApi.Json))!;
    }

    private async Task<int> Stock(int productId) =>
        (await _admin.GetFromJsonAsync<ProductDto>($"/api/products/{productId}", TestApi.Json))!.StockQuantity;

    private async Task<int> MovementCount(int productId)
    {
        using var db = _api.Db.CreateContext();
        return await db.StockMovements.CountAsync(m => m.ProductId == productId);
    }
}
