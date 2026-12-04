using Microsoft.EntityFrameworkCore;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Persistence;

namespace SalesInventory.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : Repository<Product>(db), IProductRepository
{
    public async Task<PagedResult<ProductDto>> SearchAsync(ProductQueryParameters q, CancellationToken ct = default)
    {
        // Start read-only and add each condition only when its parameter has a value.
        var query = Db.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q.Keyword))
        {
            var term = q.Keyword.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Sku.Contains(term) ||
                                     (p.Description != null && p.Description.Contains(term)));
        }
        if (q.CategoryId is { } categoryId) query = query.Where(p => p.CategoryId == categoryId);
        if (q.MinPrice is { } min) query = query.Where(p => p.SalePrice >= min);
        if (q.MaxPrice is { } max) query = query.Where(p => p.SalePrice <= max);
        if (q.ActiveOnly) query = query.Where(p => p.IsActive);

        // Whitelisted sort columns only; never build ORDER BY from raw client input.
        query = (q.SortBy?.ToLowerInvariant(), q.SortDescending) switch
        {
            ("price", false) => query.OrderBy(p => p.SalePrice).ThenBy(p => p.Id),
            ("price", true) => query.OrderByDescending(p => p.SalePrice).ThenBy(p => p.Id),
            ("stock", false) => query.OrderBy(p => p.StockQuantity).ThenBy(p => p.Id),
            ("stock", true) => query.OrderByDescending(p => p.StockQuantity).ThenBy(p => p.Id),
            (_, true) => query.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
            _ => query.OrderBy(p => p.Name).ThenBy(p => p.Id)
        };

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            // Projection: only the columns the grid needs, Category name via JOIN.
            .Select(p => new ProductDto(p.Id, p.Sku, p.Name, p.Description, p.Unit, p.SalePrice, p.StockQuantity,
                p.CategoryId, p.Category!.Name, p.IsActive, p.ReorderLevel, p.ImageUrl))
            .ToListAsync(ct);
        return new PagedResult<ProductDto>(items, total, q.Page, q.PageSize);
    }

    public Task<Product?> GetByIdWithCategoryAsync(int id, CancellationToken ct = default) =>
        Db.Products.AsNoTracking().Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id, ct);

    // Filter, projection and ordering are all translated to SQL (read-only, no entity tracking).
    public Task<List<LowStockProductDto>> GetLowStockAsync(CancellationToken ct = default) =>
        Db.Products.AsNoTracking()
            .Where(p => p.IsActive && p.ReorderLevel > 0 && p.StockQuantity <= p.ReorderLevel)
            .OrderByDescending(p => p.ReorderLevel - p.StockQuantity).ThenBy(p => p.Id)
            .Select(p => new LowStockProductDto(p.Id, p.Name, p.Sku, p.StockQuantity, p.ReorderLevel,
                p.ReorderLevel - p.StockQuantity))
            .ToListAsync(ct);
}
