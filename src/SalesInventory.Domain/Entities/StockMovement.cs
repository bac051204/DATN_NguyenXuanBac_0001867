namespace SalesInventory.Domain.Entities;

public enum StockMovementType
{
    Import,
    Sale,
    Adjustment
}

/// <summary>Document types a stock movement can point back to.</summary>
public static class StockReferenceTypes
{
    public const string PurchaseOrder = "PurchaseOrder";
    public const string SalesOrder = "SalesOrder";
    public const string StockCount = "StockCount";
}

/// <summary>System-generated Reason values, so reports can filter on them.</summary>
public static class StockMovementReasons
{
    public const string CancelImport = "CancelImport";
    public const string CancelSale = "CancelSale";
    public const string OpeningBalance = "OpeningBalance";
}

/// <summary>
/// Insert-only stock ledger: the source of truth for stock. Products.StockQuantity is a cache
/// updated in the same transaction (docs/database-design.md section 4). Rows are never edited or deleted.
/// </summary>
public class StockMovement
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public StockMovementType MovementType { get; set; }
    /// <summary>Positive = stock in, negative = stock out.</summary>
    public int Quantity { get; set; }
    /// <summary>Stock right after this movement; equals the new Products.StockQuantity.</summary>
    public int QuantityAfter { get; set; }
    public string ReferenceType { get; set; } = string.Empty;
    public int? ReferenceId { get; set; }
    public string? Reason { get; set; }
    /// <summary>Unit cost of an Import (used for the weighted average cost).</summary>
    public decimal? UnitCost { get; set; }
    public string? CreatedByUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
