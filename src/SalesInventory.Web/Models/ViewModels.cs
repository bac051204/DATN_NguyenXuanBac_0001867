namespace SalesInventory.Web.Models;

/// <summary>One line of the purchase order being built (component state only).</summary>
public class PurchaseItemVm
{
    public int ProductId { get; init; }
    public string Sku { get; init; } = string.Empty;
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal => Quantity * UnitCost;
}

/// <summary>One line of the POS cart (component state only); the server re-prices it.</summary>
public class CartLineVm
{
    public int ProductId { get; init; }
    public string Sku { get; init; } = string.Empty;
    public string ProductName { get; init; } = string.Empty;
    public decimal UnitPrice { get; init; }
    public int Available { get; init; }
    public int Quantity { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
    public bool ExceedsStock => Quantity > Available;
}
