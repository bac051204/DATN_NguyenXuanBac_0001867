namespace SalesInventory.Application.Dtos;

/// <summary>
/// Product as returned to every role. PurchasePrice / AverageCost are internal (FR-15) and not exposed here.
/// </summary>
public record ProductDto(
    int Id,
    string Sku,
    string Name,
    string? Description,
    string Unit,
    decimal SalePrice,
    int StockQuantity,
    int CategoryId,
    string? CategoryName,
    bool IsActive,
    int ReorderLevel,
    string? ImageUrl = null);

/// <summary>
/// StockQuantity is the opening stock, recorded as an OpeningBalance movement.
/// Validation rules: Validators/ProductValidators.cs.
/// </summary>
public record CreateProductDto(
    string Sku,
    string Name,
    decimal PurchasePrice,
    decimal SalePrice,
    int StockQuantity,
    int CategoryId,
    string? Description = null,
    string Unit = "Cái",
    int ReorderLevel = 0);

/// <summary>No Sku (not editable after creation, FR-12) and no StockQuantity (changes only via stock movements).</summary>
public record UpdateProductDto(
    string Name,
    decimal PurchasePrice,
    decimal SalePrice,
    int CategoryId,
    string? Description = null,
    string Unit = "Cái",
    bool IsActive = true,
    int ReorderLevel = 0);

/// <summary>Product at or below its reorder level; Shortage = ReorderLevel - StockQuantity (min 0).</summary>
public record LowStockProductDto(int Id, string Name, string Sku, int StockQuantity, int ReorderLevel, int Shortage);

/// <summary>Manual stock adjustment by Admin (FR-41): positive = in, negative = out; Reason is mandatory.</summary>
public record AdjustStockDto(int Delta, string Reason);

/// <summary>Query string of GET /api/products. Every filter is optional; only set ones are applied.</summary>
public class ProductQueryParameters
{
    public const int MaxPageSize = 100;
    private int _page = 1;
    private int _pageSize = 20;

    /// <summary>Searched in name, SKU and description.</summary>
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    /// <summary>Whitelist: name | price | stock. Anything else sorts by name.</summary>
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; }
    /// <summary>When true, only products that are on sale (IsActive).</summary>
    public bool ActiveOnly { get; set; }

    public int Page { get => _page; set => _page = Math.Max(1, value); }
    public int PageSize { get => _pageSize; set => _pageSize = Math.Clamp(value, 1, MaxPageSize); }
}

/// <summary>Internal prices, Admin only (FR-15).</summary>
/// <summary>Response of the image upload.</summary>
public record ProductImageDto(int Id, string ImageUrl);

/// <summary>Internal prices, Admin only (FR-15).</summary>
public record ProductPricingDto(int Id, decimal PurchasePrice, decimal AverageCost);
