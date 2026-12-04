using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SalesInventory.Application.Dtos;
using SalesInventory.Domain;

namespace SalesInventory.Api.Tests;

/// <summary>Bài 43: image upload validation and storage.</summary>
public class ProductImageTests : IDisposable
{
    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly TestApi _api = new();
    private readonly HttpClient _admin;
    private readonly int _productId;

    public ProductImageTests()
    {
        _admin = _api.AsAdminAsync().GetAwaiter().GetResult();
        var created = _admin.PostAsJsonAsync("/api/products", new CreateProductDto("IMG-1", "Có ảnh", 0, 1, 0, 1)).GetAwaiter().GetResult();
        _productId = created.Content.ReadFromJsonAsync<ProductDto>(TestApi.Json).GetAwaiter().GetResult()!.Id;
    }

    public void Dispose() => _api.Dispose();

    private static MultipartFormDataContent File(string name, string contentType, byte[] bytes)
    {
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        return new MultipartFormDataContent { { file, "file", name } };
    }

    private string[] StoredFiles()
    {
        var dir = Path.Combine(_api.WebRoot, "uploads", "products");
        return Directory.Exists(dir) ? Directory.GetFiles(dir) : [];
    }

    [Fact]
    public async Task ValidPng_Returns200_SavesUnderGuidName_AndUpdatesProduct()
    {
        var response = await _admin.PostAsync($"/api/products/{_productId}/image",
            File("../../evil name.png", "image/png", [.. PngHeader, 1, 2, 3]));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = (await response.Content.ReadFromJsonAsync<ProductImageDto>(TestApi.Json))!;
        Assert.Matches(@"^/uploads/products/[0-9a-f]{32}\.png$", result.ImageUrl);
        Assert.Single(StoredFiles());
        Assert.Equal(result.ImageUrl, (await _admin.GetFromJsonAsync<ProductDto>($"/api/products/{_productId}", TestApi.Json))!.ImageUrl);
        Assert.Equal(HttpStatusCode.OK, (await _api.Anonymous().GetAsync(result.ImageUrl)).StatusCode); // served as static file
    }

    [Fact]
    public async Task ReplacingImage_DeletesOldFile()
    {
        await _admin.PostAsync($"/api/products/{_productId}/image", File("a.png", "image/png", [.. PngHeader, 1]));
        await _admin.PostAsync($"/api/products/{_productId}/image", File("b.png", "image/png", [.. PngHeader, 2]));

        Assert.Single(StoredFiles());
    }

    [Theory]
    [InlineData("note.txt", "text/plain")]
    [InlineData("note.png", "text/plain")]
    [InlineData("note.txt", "image/png")]
    public async Task WrongTypeOrExtension_Returns400_NoFile(string name, string contentType)
    {
        var response = await _admin.PostAsync($"/api/products/{_productId}/image", File(name, contentType, [.. PngHeader]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(StoredFiles());
    }

    [Fact]
    public async Task FakePng_TextContentWithPngName_Returns400()
    {
        var response = await _admin.PostAsync($"/api/products/{_productId}/image", File("x.png", "image/png", "hello"u8.ToArray()));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(StoredFiles());
    }

    [Fact]
    public async Task Over2MB_Returns400_NoFile()
    {
        var big = new byte[2 * 1024 * 1024 + 1];
        PngHeader.CopyTo(big, 0);

        var response = await _admin.PostAsync($"/api/products/{_productId}/image", File("big.png", "image/png", big));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(StoredFiles());
    }

    [Fact]
    public async Task NonAdmin_Returns403()
    {
        var warehouse = await _api.AsRoleAsync(AppRoles.WarehouseManager);

        var response = await warehouse.PostAsync($"/api/products/{_productId}/image", File("a.png", "image/png", [.. PngHeader]));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
