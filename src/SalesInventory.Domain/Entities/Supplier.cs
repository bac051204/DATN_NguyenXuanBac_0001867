namespace SalesInventory.Domain.Entities;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }

    // No direct link to Product: suppliers relate to products through
    // PurchaseOrder / PurchaseOrderItem (see docs/database-design.md 5.2).
}
