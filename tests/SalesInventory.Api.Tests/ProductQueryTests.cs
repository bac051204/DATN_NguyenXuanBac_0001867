using System.Net;
using System.Net.Http.Json;
using SalesInventory.Application.Dtos;
using SalesInventory.Domain;

namespace SalesInventory.Api.Tests;

/// <summary>Bài 39/44: server-side filtering, sorting and paging of GET /api/products.</summary>
public class ProductQueryTests : IDisposable
{
    private readonly TestApi _api = new();
    private readonly HttpClient _admin;

    public ProductQueryTests()
    {
        _admin = _api.AsAdminAsync().GetAwaiter().GetResult();
        Seed().GetAwaiter().GetResult();
    }

    public void Dispose() => _api.Dispose();

    private async Task Seed()
    {
        var rows = new[]
        {
            ("BUT-01", "Bút bi xanh", 5000m, 30, 1),
            ("BUT-02", "Bút chì", 3000m, 5, 1),
            ("VO-01", "Vở 200 trang", 16000m, 12, 1),
            ("CHAO-01", "Chảo chống dính", 210000m, 2, 2),
            ("GAO-01", "Gạo ST25", 185000m, 40, 3),
        };
        foreach (var (sku, name, price, stock, category) in rows)
            (await _admin.PostAsJsonAsync("/api/products", new CreateProductDto(sku, name, 0, price, stock, category))).EnsureSuccessStatusCode();
    }

    private async Task<PagedResult<ProductDto>> Get(string query) =>
        (await _admin.GetFromJsonAsync<PagedResult<ProductDto>>($"/api/products?{query}", TestApi.Json))!;

    [Fact]
    public async Task Keyword_MatchesNameOrSku()
    {
        Assert.Equal(new[] { "BUT-01", "BUT-02" }, (await Get("keyword=Bút")).Items.Select(p => p.Sku)); // "Bút bi" < "Bút chì"
        Assert.Equal("GAO-01", Assert.Single((await Get("keyword=GAO")).Items).Sku);
    }

    [Fact]
    public async Task CategoryAndPriceRange_Filter()
    {
        var page = await Get("categoryId=1&minPrice=4000&maxPrice=20000");

        Assert.Equal(new[] { "BUT-01", "VO-01" }, page.Items.Select(p => p.Sku).OrderBy(s => s));
    }

    [Fact]
    // Sorting by price is checked against SQL Server in the manual smoke test: SQLite cannot ORDER BY decimal.
    public async Task SortByStock_AndUnknownSortFallsBackToName()
    {
        Assert.Equal("GAO-01", (await Get("sortBy=stock&sortDescending=true")).Items[0].Sku);
        Assert.Equal("BUT-01", (await Get("sortBy=DROP TABLE")).Items[0].Sku); // "Bút bi xanh" first by name
        Assert.Equal("CHAO-01", (await Get("sortBy=stock")).Items[0].Sku);
    }

    [Fact]
    public async Task Paging_ReturnsTotalsAndClampsPageSize()
    {
        var page2 = await Get("page=2&pageSize=2&sortBy=name");
        Assert.Equal((2, 5, 3, 2), (page2.Items.Count, page2.TotalCount, page2.TotalPages, page2.Page));

        var huge = await Get("pageSize=1000");
        Assert.Equal(ProductQueryParameters.MaxPageSize, huge.PageSize);
    }

    [Fact]
    public async Task Pricing_AdminOnly()
    {
        var id = (await Get("keyword=GAO")).Items[0].Id;
        var sales = await _api.AsRoleAsync(AppRoles.SalesStaff);

        Assert.Equal(HttpStatusCode.Forbidden, (await sales.GetAsync($"/api/products/{id}/pricing")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _admin.GetAsync($"/api/products/{id}/pricing")).StatusCode);
    }
}
