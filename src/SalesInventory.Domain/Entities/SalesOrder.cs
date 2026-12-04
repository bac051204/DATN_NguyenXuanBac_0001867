namespace SalesInventory.Domain.Entities;

public enum SalesOrderStatus
{
    Draft,
    Completed,
    Cancelled
}

/// <summary>
/// Sales order ("đơn bán"). Only Completed orders affect stock and revenue.
/// Money: LineTotal = Quantity * UnitPrice; TotalAmount = Subtotal - DiscountAmount (never negative).
/// </summary>
public class SalesOrder
{
    public int Id { get; set; }
    /// <summary>HD-yyyyMMdd-xxxx (FR-BAN-01), date in Vietnam time.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Null = walk-in customer ("Khách lẻ", FR-23).</summary>
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public DateTime OrderDate { get; set; }
    public SalesOrderStatus Status { get; set; }
    public string? Note { get; set; }

    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }

    /// <summary>Staff who created the order; null only for orders migrated from the old Orders table.</summary>
    public string? CreatedByUserId { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CancelledByUserId { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancelReason { get; set; }

    public List<SalesOrderItem> Items { get; set; } = new();
}

public class SalesOrderItem
{
    public int Id { get; set; }
    public int SalesOrderId { get; set; }
    public SalesOrder? SalesOrder { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    /// <summary>Snapshot of the product name at the time of sale.</summary>
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    /// <summary>Sale price locked when the order completes (FR-BAN-08).</summary>
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    /// <summary>Average cost at the time of sale (FR-BAN-12), for gross-profit reports.</summary>
    public decimal? UnitCost { get; set; }
}
