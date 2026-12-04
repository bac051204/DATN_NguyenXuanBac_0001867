using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SalesInventory.Infrastructure.Persistence;
using SalesInventory.Application.Dtos;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Api.Tests;

public class ApiIntegrationTests : IDisposable
{
    private static readonly JsonSerializerOptions Json = TestApi.Json;

    // Each test class instance gets its own API + SQLite database; the client is logged in as Admin.
    private readonly TestApi _api = new();
    private readonly HttpClient _client;

    public ApiIntegrationTests()
    {
        _client = _api.AsAdminAsync().GetAwaiter().GetResult();
    }

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task Health_Returns200WithStatusOk()
    {
        var response = await _api.Anonymous().GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("{\"status\":\"ok\"}", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ProductCrud_FullFlow()
    {
        // POST
        var created = await _client.PostAsJsonAsync("/api/products",
            new CreateProductDto("SP001", "Bút bi", 0, 5000, 10, 1));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var product = (await created.Content.ReadFromJsonAsync<ProductDto>(Json))!;

        // GET list + GET by id
        var all = await _client.GetFromJsonAsync<PagedResult<ProductDto>>("/api/products", Json);
        Assert.Single(all!.Items);
        Assert.DoesNotContain("purchasePrice", await _client.GetStringAsync("/api/products"), StringComparison.OrdinalIgnoreCase);
        Assert.Equal("Bút bi", (await GetProduct(product.Id)).Name);

        // PUT
        var updated = await _client.PutAsJsonAsync($"/api/products/{product.Id}",
            new UpdateProductDto("Bút bi xanh", 0, 6000, 2));
        updated.EnsureSuccessStatusCode();
        var afterUpdate = await GetProduct(product.Id);
        Assert.Equal((6000m, 2), (afterUpdate.SalePrice, afterUpdate.CategoryId));

        // DELETE: a product with stock history is kept (409); one without history is removed (204).
        Assert.Equal(HttpStatusCode.Conflict, (await _client.DeleteAsync($"/api/products/{product.Id}")).StatusCode);
        var fresh = await CreateProduct("SP002", stock: 0);
        var deleted = await _client.DeleteAsync($"/api/products/{fresh.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/products/{fresh.Id}")).StatusCode);
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(1000, -1)]
    public async Task CreateProduct_NegativePriceOrStock_Returns400(decimal price, int stock)
    {
        var response = await _client.PostAsJsonAsync("/api/products",
            new CreateProductDto("SP001", "Bút bi", 0, price, stock, 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProduct_NegativePrice_Returns400()
    {
        var product = await CreateProduct("SP001", stock: 1);

        var response = await _client.PutAsJsonAsync($"/api/products/{product.Id}",
            new UpdateProductDto("Bút bi", 0, -5, 1));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_DuplicateSku_Returns409()
    {
        await CreateProduct("SP001", stock: 1);

        var response = await _client.PostAsJsonAsync("/api/products",
            new CreateProductDto("SP001", "Khác", 0, 1, 1, 1));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task DeleteProduct_Missing_Returns404()
    {
        var response = await _client.DeleteAsync("/api/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Categories_GetAll_ReturnsSeededCategories()
    {
        var all = await _client.GetFromJsonAsync<List<CategoryDto>>("/api/categories", Json);

        Assert.Equal(3, all!.Count);
    }

    [Fact]
    public async Task CreateCategory_ThenGetById_Returns201AndCategory()
    {
        var created = await _client.PostAsJsonAsync("/api/categories", new { name = "Đồ uống", description = "Nước giải khát" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var category = (await created.Content.ReadFromJsonAsync<CategoryDto>(Json))!;

        var fetched = await _client.GetFromJsonAsync<CategoryDto>($"/api/categories/{category.Id}", Json);
        Assert.Equal("Đồ uống", fetched!.Name);
    }

    [Fact]
    public async Task CreateCategory_BlankName_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/categories", new { name = "   " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateThenDeleteCategory_Returns204()
    {
        var created = await _client.PostAsJsonAsync("/api/categories", new CreateCategoryDto("Tạm", null));
        var category = (await created.Content.ReadFromJsonAsync<CategoryDto>(Json))!;

        var updated = await _client.PutAsJsonAsync($"/api/categories/{category.Id}", new UpdateCategoryDto("Đồ uống", "Nước"));
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
        Assert.Equal("Đồ uống", (await _client.GetFromJsonAsync<CategoryDto>($"/api/categories/{category.Id}", Json))!.Name);

        var deleted = await _client.DeleteAsync($"/api/categories/{category.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/categories/{category.Id}")).StatusCode);
    }

    [Fact]
    public async Task DeleteCategory_WithProducts_Returns409()
    {
        await CreateProduct("SP001", stock: 1);

        var response = await _client.DeleteAsync("/api/categories/1");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetCategory_Missing_Returns404()
    {
        var response = await _client.GetAsync("/api/categories/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<ProductDto> CreateProduct(string sku, int stock)
    {
        var response = await _client.PostAsJsonAsync("/api/products",
            new CreateProductDto(sku, $"Sản phẩm {sku}", 0, 1000, stock, 1));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProductDto>(Json))!;
    }

    private async Task<ProductDto> GetProduct(int id) =>
        (await _client.GetFromJsonAsync<ProductDto>($"/api/products/{id}", Json))!;
}
