namespace SalesInventory.Domain.Entities;

public class Supplier
{
    public int Id { get; set; }
    /// <summary>Business code, unique (e.g. "NCC001").</summary>
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    /// <summary>False = "Ngừng hợp tác" (FR-17): cannot be chosen for new purchase orders.</summary>
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // No direct link to Product: suppliers relate to products through
    // PurchaseOrder / PurchaseOrderItem (see docs/database-design.md 5.2).
}
