using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Repositories;

/// <summary>Product-specific queries that need the Category navigation loaded.</summary>
public interface IProductRepository : IRepository<Product>
{
    /// <summary>Filters, sorts, pages and projects to ProductDto in SQL.</summary>
    Task<Dtos.PagedResult<Dtos.ProductDto>> SearchAsync(Dtos.ProductQueryParameters query, CancellationToken ct = default);
    Task<Product?> GetByIdWithCategoryAsync(int id, CancellationToken ct = default);
    /// <summary>Active products with ReorderLevel &gt; 0 and StockQuantity &lt;= ReorderLevel, most short first.</summary>
    Task<List<Dtos.LowStockProductDto>> GetLowStockAsync(CancellationToken ct = default);
}
