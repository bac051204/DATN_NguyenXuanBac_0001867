using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Services;

/// <summary>Category use cases; business validation lives here, data access goes through repositories.</summary>
public class CategoryService(IRepository<Category> categories, IRepository<Product> products) : ICategoryService
{
    private const int NameMaxLength = 100;

    public async Task<List<CategoryDto>> GetCategoriesAsync(CancellationToken ct = default) =>
        (await categories.GetAllAsync(ct)).OrderBy(c => c.Id).Select(ToDto).ToList();

    public async Task<CategoryDto> GetCategoryAsync(int id, CancellationToken ct = default) =>
        ToDto(await FindAsync(id, ct));

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto, CancellationToken ct = default)
    {
        var category = new Category { Name = ValidateName(dto.Name), Description = Normalize(dto.Description) };
        await categories.AddAsync(category, ct);
        await categories.SaveChangesAsync(ct);
        return ToDto(category);
    }

    public async Task UpdateCategoryAsync(int id, UpdateCategoryDto dto, CancellationToken ct = default)
    {
        var category = await FindAsync(id, ct);
        category.Name = ValidateName(dto.Name);
        category.Description = Normalize(dto.Description);
        await categories.SaveChangesAsync(ct);
    }

    public async Task DeleteCategoryAsync(int id, CancellationToken ct = default)
    {
        var category = await FindAsync(id, ct);
        // FK is Restrict: deleting a category that still has products would fail in SQL anyway.
        if (await products.AnyAsync(p => p.CategoryId == id, ct))
            throw new BusinessRuleException($"Không thể xóa danh mục '{category.Name}' vì còn sản phẩm.");
        categories.Delete(category);
        await categories.SaveChangesAsync(ct);
    }

    private async Task<Category> FindAsync(int id, CancellationToken ct) =>
        await categories.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Không tìm thấy danh mục {id}.");

    private static string ValidateName(string? name)
    {
        var trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
            throw new InvalidInputException("Tên danh mục không được để trống.");
        if (trimmed.Length > NameMaxLength)
            throw new InvalidInputException($"Tên danh mục tối đa {NameMaxLength} ký tự.");
        return trimmed;
    }

    private static string? Normalize(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static CategoryDto ToDto(Category c) => new(c.Id, c.Name, c.Description);
}
