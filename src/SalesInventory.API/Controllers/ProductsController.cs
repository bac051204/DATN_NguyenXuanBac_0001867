using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Api.Auth;
using SalesInventory.Domain;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;

namespace SalesInventory.Api.Controllers;

/// <summary>Product CRUD; the controller only talks to <see cref="IProductService"/>.</summary>
[ApiController]
[Route("api/products")]
[Authorize] // GET: any logged-in role (SRS 3.2: R for everyone)
public class ProductsController(IProductService products) : ControllerBase
{
    /// <summary>Searches products with optional keyword, category, price range, sorting and paging.</summary>
    [HttpGet]
    public Task<PagedResult<ProductDto>> Search([FromQuery] ProductQueryParameters query, CancellationToken ct) =>
        products.SearchAsync(query, ct);

    /// <summary>Gets one product by id (404 if missing).</summary>
    [HttpGet("{id:int}")]
    public Task<ProductDto> GetById(int id, CancellationToken ct) => products.GetByIdAsync(id, ct);

    /// <summary>
    /// Uploads the product image (Admin only): JPG/PNG/WEBP up to 2 MB, stored under a random name.
    /// 400 for a wrong type, an oversized file or content that is not really an image.
    /// </summary>
    [HttpPost("{id:int}/image")]
    [Authorize(Roles = AppRoles.Admin)]
    [RequestSizeLimit(3 * 1024 * 1024)] // hard stop slightly above the 2 MB business limit
    [Consumes("multipart/form-data")]
    public async Task<ProductImageDto> UploadImage(int id, IFormFile file, [FromServices] IProductImageService images, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var url = await images.UploadAsync(id, file.FileName, file.ContentType, file.Length, stream, ct);
        return new ProductImageDto(id, url);
    }

    /// <summary>Purchase price and weighted average cost (Admin only, FR-15).</summary>
    [HttpGet("{id:int}/pricing")]
    [Authorize(Roles = AppRoles.Admin)]
    public Task<ProductPricingDto> GetPricing(int id, CancellationToken ct) => products.GetPricingAsync(id, ct);

    /// <summary>Active products at or below their ReorderLevel (ReorderLevel &gt; 0), most short first.</summary>
    [HttpGet("low-stock")]
    public Task<List<LowStockProductDto>> GetLowStock(CancellationToken ct) => products.GetLowStockAsync(ct);

    /// <summary>Creates a product (409 if the SKU already exists).</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)] // SRS 3.2: only Admin creates/updates/deletes catalogue data
    public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto, CancellationToken ct)
    {
        var product = await products.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    /// <summary>Updates a product's catalogue data; stock is not editable here.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto, CancellationToken ct)
    {
        await products.UpdateAsync(id, dto, ct);
        return NoContent();
    }

    /// <summary>Deletes a product (409 if it appears in an order).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await products.DeleteAsync(id, ct);
        return NoContent();
    }

    /// <summary>Manual stock adjustment with a mandatory reason: positive delta = in, negative = out (Admin only).</summary>
    [HttpPost("{id:int}/stock")]
    [Authorize(Roles = AppRoles.Admin)] // FR-41: only Admin changes stock outside purchase/sales documents
    public Task<ProductDto> AdjustStock(int id, AdjustStockDto dto, CancellationToken ct) =>
        products.AdjustStockAsync(id, dto.Delta, dto.Reason, ct);
}
