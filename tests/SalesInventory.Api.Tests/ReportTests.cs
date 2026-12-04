using System.Net;
using System.Net.Http.Json;
using SalesInventory.Application.Dtos;
using SalesInventory.Domain;

namespace SalesInventory.Api.Tests;

/// <summary>Bài 45-47: dashboard, monthly revenue, Excel and PDF exports.</summary>
public class ReportTests : IDisposable
{
    private readonly TestApi _api = new();
    private readonly HttpClient _admin;

    public ReportTests() => _admin = _api.AsAdminAsync().GetAwaiter().GetResult();

    public void Dispose() => _api.Dispose();

    private async Task<int> Sell(HttpClient client, int productId, int quantity, decimal discount = 0)
    {
        var response = await client.PostAsJsonAsync("/api/sales-orders",
            new CreateSalesOrderDto(null, discount, null, [new CreateSalesOrderItemDto(productId, quantity)]));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CreateSalesOrderResultDto>(TestApi.Json))!.Order.Id;
    }

    private async Task<ProductDto> Product(string sku, int stock, int reorderLevel = 0)
    {
        var r = await _admin.PostAsJsonAsync("/api/products", new CreateProductDto(sku, sku, 1000, 3000, stock, 1, ReorderLevel: reorderLevel));
        r.EnsureSuccessStatusCode();
        return (await r.Content.ReadFromJsonAsync<ProductDto>(TestApi.Json))!;
    }

    [Fact]
    public async Task Dashboard_SumsCompletedOrdersOnly_InventoryAtCost_LowStock()
    {
        var a = await Product("A-1", stock: 10, reorderLevel: 8);
        await Sell(_admin, a.Id, 2, discount: 1000);            // 6000 - 1000 = 5000
        var cancelled = await Sell(_admin, a.Id, 1);             // cancelled below, excluded
        await _admin.PostAsJsonAsync($"/api/sales-orders/{cancelled}/cancel", new CancelSalesOrderDto("Khách đổi ý"));

        var summary = (await _admin.GetFromJsonAsync<DashboardSummaryDto>("/api/dashboard/summary", TestApi.Json))!;

        Assert.Equal((5000m, 1), (summary.TotalRevenue, summary.OrderCount));
        Assert.Equal(8 * 1000m, summary.InventoryValue); // 8 left x average cost 1000
        Assert.Equal(1, summary.LowStockCount);
        Assert.Equal("A-1", Assert.Single(summary.LowStockItems).Sku);
    }

    [Fact]
    public async Task RevenueByMonth_GroupsCurrentMonth()
    {
        var a = await Product("B-1", stock: 10);
        await Sell(_admin, a.Id, 1);
        await Sell(_admin, a.Id, 2);

        var rows = (await _admin.GetFromJsonAsync<List<RevenueByPeriodDto>>("/api/reports/revenue", TestApi.Json))!;

        var month = Assert.Single(rows);
        Assert.Equal(DateTime.UtcNow.AddHours(7).ToString("yyyy-MM"), month.Period);
        Assert.Equal((9000m, 2), (month.Revenue, month.OrderCount));
    }

    [Fact]
    public async Task Revenue_FromAfterTo_Returns400()
    {
        var response = await _admin.GetAsync("/api/reports/revenue?from=2026-12-01&to=2026-01-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Reports_SalesStaff403()
    {
        var sales = await _api.AsRoleAsync(AppRoles.SalesStaff);

        Assert.Equal(HttpStatusCode.Forbidden, (await sales.GetAsync("/api/dashboard/summary")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await sales.GetAsync("/api/reports/revenue")).StatusCode);
    }

    [Fact]
    public async Task RevenueExcel_ReturnsXlsx()
    {
        var a = await Product("C-1", stock: 5);
        await Sell(_admin, a.Id, 1);

        var response = await _admin.GetAsync("/api/reports/revenue/excel");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("revenue-report.xlsx", response.Content.Headers.ContentDisposition?.FileName);
        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal("PK"u8.ToArray(), bytes[..2]); // xlsx is a zip package
    }

    [Fact]
    public async Task InvoicePdf_OwnerAndAdmin200_OtherStaff403()
    {
        var a = await Product("D-1", stock: 5);
        var staffA = await _api.AsRoleAsync(AppRoles.SalesStaff);
        var staffB = await _api.AsRoleAsync(AppRoles.SalesStaff);
        var orderId = await Sell(staffA, a.Id, 1);

        var own = await staffA.GetAsync($"/api/sales-orders/{orderId}/invoice-pdf");
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Equal("application/pdf", own.Content.Headers.ContentType?.MediaType);
        Assert.Equal($"invoice-{orderId}.pdf", own.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal("%PDF"u8.ToArray(), (await own.Content.ReadAsByteArrayAsync())[..4]);

        Assert.Equal(HttpStatusCode.OK, (await _admin.GetAsync($"/api/sales-orders/{orderId}/invoice-pdf")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await staffB.GetAsync($"/api/sales-orders/{orderId}/invoice-pdf")).StatusCode);
    }
}
