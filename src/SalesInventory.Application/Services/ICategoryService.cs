using SalesInventory.Application.Dtos;

namespace SalesInventory.Application.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<CategoryDto> GetCategoryAsync(int id, CancellationToken ct = default);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto, CancellationToken ct = default);
    Task UpdateCategoryAsync(int id, UpdateCategoryDto dto, CancellationToken ct = default);
    Task DeleteCategoryAsync(int id, CancellationToken ct = default);
}
