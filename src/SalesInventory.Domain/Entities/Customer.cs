namespace SalesInventory.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }

    // One customer places many sales orders.
    public List<SalesOrder> SalesOrders { get; set; } = new();
}
