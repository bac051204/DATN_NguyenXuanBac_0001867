using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SalesInventory.Application.Dtos;
using SalesInventory.Domain;

namespace SalesInventory.Api.Tests;

/// <summary>Week 6 over HTTP: customers, sales orders, low stock, permissions.</summary>
public class SalesFlowTests : IDisposable
{
    private readonly TestApi _api = new();
    private readonly HttpClient _admin;

    public SalesFlowTests() => _admin = _api.AsAdminAsync().GetAwaiter().GetResult();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task CustomerCrud_PagingAndSearch()
    {
        var sales = await _api.AsRoleAsync(AppRoles.SalesStaff);
        for (var i = 1; i <= 3; i++)
            (await sales.PostAsJsonAsync("/api/customers", new CreateCustomerDto($"Khách {i}", $"090000000{i}", null, null))).EnsureSuccessStatusCode();

        var page = await sales.GetFromJsonAsync<PagedResult<CustomerDto>>("/api/customers?page=1&pageSize=2", TestApi.Json);
        Assert.Equal((2, 3, 2), (page!.Items.Count, page.TotalCount, page.TotalPages));
        var found = await sales.GetFromJsonAsync<PagedResult<CustomerDto>>("/api/customers?search=0900000002", TestApi.Json);
        var customer = Assert.Single(found!.Items);

        var update = await sales.PutAsJsonAsync($"/api/customers/{customer.Id}", new UpdateCustomerDto("Đổi tên", customer.Phone, "a@b.vn", null));
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await sales.DeleteAsync($"/api/customers/{customer.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await _admin.DeleteAsync($"/api/customers/{customer.Id}")).StatusCode);
    }

    [Fact]
    public async Task CreateCustomer_MissingName400_DuplicatePhone409()
    {
        var missing = await _admin.PostAsJsonAsync("/api/customers", new { phone = "0912345678" });
        Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);

        await _admin.PostAsJsonAsync("/api/customers", new CreateCustomerDto("A", "0911111111", null, null));
        var dup = await _admin.PostAsJsonAsync("/api/customers", new CreateCustomerDto("B", "0911111111", null, null));
        Assert.Equal(HttpStatusCode.Conflict, dup.StatusCode);
    }

    [Fact]
    public async Task Sale_WithinStock_Returns201_DeductsStock_LinksCustomer()
    {
        var customer = await (await _admin.PostAsJsonAsync("/api/customers", new CreateCustomerDto("Lan", "0922222222", null, null)))
            .Content.ReadFromJsonAsync<CustomerDto>(TestApi.Json);
        var product = await CreateProduct("SP-1", stock: 10);

        var response = await _admin.PostAsJsonAsync("/api/sales-orders",
            new CreateSalesOrderDto(customer!.Id, 1000, null, [new CreateSalesOrderItemDto(product.Id, 3)]));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var result = (await response.Content.ReadFromJsonAsync<CreateSalesOrderResultDto>(TestApi.Json))!;
        Assert.Equal(("Lan", 3 * 2000m - 1000m), (result.Order.CustomerName, result.Order.TotalAmount));
        Assert.Equal(7, await Stock(product.Id));
    }

    [Fact]
    public async Task Sale_OverStock_Returns409ProblemDetailsWithShortages_StockUnchanged()
    {
        var product = await CreateProduct("SP-2", stock: 2);

        var response = await _admin.PostAsJsonAsync("/api/sales-orders",
            new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, 5)]));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var shortage = body.RootElement.GetProperty("shortages")[0];
        Assert.Equal((5, 2), (shortage.GetProperty("requested").GetInt32(), shortage.GetProperty("available").GetInt32()));
        Assert.Contains("Không đủ tồn kho", body.RootElement.GetProperty("title").GetString());
        Assert.Equal(2, await Stock(product.Id));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10000)]
    public async Task Sale_InvalidQuantity_Returns400(int quantity)
    {
        var product = await CreateProduct("SP-3", stock: 2);

        var response = await _admin.PostAsJsonAsync("/api/sales-orders",
            new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, quantity)]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SalesStaff_SeesOnlyOwnOrders_AndCannotCancel()
    {
        var product = await CreateProduct("SP-4", stock: 10);
        var staffA = await _api.AsRoleAsync(AppRoles.SalesStaff);
        var staffB = await _api.AsRoleAsync(AppRoles.SalesStaff);
        var created = await staffA.PostAsJsonAsync("/api/sales-orders", new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, 1)]));
        var order = (await created.Content.ReadFromJsonAsync<CreateSalesOrderResultDto>(TestApi.Json))!.Order;

        Assert.Equal(HttpStatusCode.OK, (await staffA.GetAsync($"/api/sales-orders/{order.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await staffB.GetAsync($"/api/sales-orders/{order.Id}")).StatusCode);
        Assert.Empty((await staffB.GetFromJsonAsync<PagedResult<SalesOrderDto>>("/api/sales-orders", TestApi.Json))!.Items);
        Assert.Single((await _admin.GetFromJsonAsync<PagedResult<SalesOrderDto>>("/api/sales-orders", TestApi.Json))!.Items);

        var cancel = await staffA.PostAsJsonAsync($"/api/sales-orders/{order.Id}/cancel", new CancelSalesOrderDto("Khách đổi ý"));
        Assert.Equal(HttpStatusCode.Forbidden, cancel.StatusCode);
        var shortReason = await _admin.PostAsJsonAsync($"/api/sales-orders/{order.Id}/cancel", new CancelSalesOrderDto("x"));
        Assert.Equal(HttpStatusCode.BadRequest, shortReason.StatusCode);
        var ok = await _admin.PostAsJsonAsync($"/api/sales-orders/{order.Id}/cancel", new CancelSalesOrderDto("Khách đổi ý"));
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(10, await Stock(product.Id));
    }

    [Fact]
    public async Task LowStockEndpoint_ListsProductAfterSale()
    {
        var product = await CreateProduct("SP-5", stock: 6, reorderLevel: 5);
        Assert.Empty((await _admin.GetFromJsonAsync<List<LowStockProductDto>>("/api/products/low-stock", TestApi.Json))!);

        var response = await _admin.PostAsJsonAsync("/api/sales-orders", new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, 3)]));
        var result = (await response.Content.ReadFromJsonAsync<CreateSalesOrderResultDto>(TestApi.Json))!;
        Assert.Single(result.LowStockWarnings);

        var low = Assert.Single((await _admin.GetFromJsonAsync<List<LowStockProductDto>>("/api/products/low-stock", TestApi.Json))!);
        Assert.Equal((product.Id, 3, 5, 2), (low.Id, low.StockQuantity, low.ReorderLevel, low.Shortage));
    }

    [Fact]
    public async Task CreateProduct_NegativeReorderLevel_Returns400()
    {
        var response = await _admin.PostAsJsonAsync("/api/products", new CreateProductDto("SP-6", "X", 0, 1, 0, 1, ReorderLevel: -1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Sale_WhenGeneratedCodeAlreadyTaken_Returns409_StockUnchanged()
    {
        // Simulates two concurrent requests: an order already holds the code the next request will generate
        // (count of today's orders = 1 -> next code ...-0002), so the save hits the unique index on Code.
        var product = await CreateProduct("SP-RACE", stock: 10);
        var today = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
        using (var db = _api.Db.CreateContext())
        {
            db.SalesOrders.Add(new SalesInventory.Domain.Entities.SalesOrder
            {
                Code = $"HD-{today:yyyyMMdd}-0002",
                OrderDate = today.UtcDateTime,
                Status = SalesInventory.Domain.Entities.SalesOrderStatus.Completed
            });
            await db.SaveChangesAsync();
        }

        var response = await _admin.PostAsJsonAsync("/api/sales-orders",
            new CreateSalesOrderDto(null, 0, null, [new CreateSalesOrderItemDto(product.Id, 1)]));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(10, await Stock(product.Id));
    }

    private async Task<ProductDto> CreateProduct(string sku, int stock, int reorderLevel = 0)
    {
        var response = await _admin.PostAsJsonAsync("/api/products", new CreateProductDto(sku, $"Sản phẩm {sku}", 1000, 2000, stock, 1, ReorderLevel: reorderLevel));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProductDto>(TestApi.Json))!;
    }

    private async Task<int> Stock(int productId) =>
        (await _admin.GetFromJsonAsync<ProductDto>($"/api/products/{productId}", TestApi.Json))!.StockQuantity;
}
