namespace SalesInventory.Domain.Entities;

public enum PurchaseOrderStatus
{
    Draft,
    Approved,
    Cancelled
}

/// <summary>
/// Purchase order ("phiếu nhập"). Stock is added only when the order is Approved,
/// never while it is a Draft (project contract).
/// </summary>
public class PurchaseOrder
{
    public int Id { get; set; }
    /// <summary>PN-yyyyMMdd-xxxx (FR-24), date in Vietnam time.</summary>
    public string Code { get; set; } = string.Empty;

    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public DateTime OrderDate { get; set; }
    public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
    public string? Note { get; set; }
    /// <summary>Sum of LineTotal, always computed on the server.</summary>
    public decimal TotalAmount { get; set; }

    public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? CancelledByUserId { get; set; }
    public DateTime? CancelledAt { get; set; }

    public List<PurchaseOrderItem> Items { get; set; } = new();
}

public class PurchaseOrderItem
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    /// <summary>Purchase unit price for this line.</summary>
    public decimal UnitCost { get; set; }
    /// <summary>Quantity * UnitCost, computed on the server.</summary>
    public decimal LineTotal { get; set; }
}
