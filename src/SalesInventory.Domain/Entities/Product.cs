namespace SalesInventory.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    /// <summary>Unit of measure, e.g. "Cái", "Hộp", "Kg".</summary>
    public string Unit { get; set; } = "Cái";
    /// <summary>False = "Ngừng kinh doanh" (FR-13): kept for history, not sold or purchased.</summary>
    public bool IsActive { get; set; } = true;
    /// <summary>Public path of the product image, e.g. /uploads/products/{guid}.png.</summary>
    public string? ImageUrl { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    /// <summary>Weighted average cost ("giá vốn"), recalculated when a purchase order is approved.</summary>
    public decimal AverageCost { get; set; }

    // Current on-hand quantity (cache). StockMovement is the source of truth.
    // Configured as a concurrency token in Infrastructure so two concurrent
    // orders cannot overwrite each other's stock deduction.
    public int StockQuantity { get; set; }

    /// <summary>Low-stock threshold (FR-38): warn when StockQuantity &lt;= ReorderLevel. 0 = no warning.</summary>
    public int ReorderLevel { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
