using SalesInventory.Application.Dtos;

namespace SalesInventory.Application.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> SearchAsync(ProductQueryParameters query, CancellationToken ct = default);
    Task<ProductPricingDto> GetPricingAsync(int id, CancellationToken ct = default);
    Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<LowStockProductDto>> GetLowStockAsync(CancellationToken ct = default);
    Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateProductDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<ProductDto> AdjustStockAsync(int id, int delta, string reason, CancellationToken ct = default);
}
