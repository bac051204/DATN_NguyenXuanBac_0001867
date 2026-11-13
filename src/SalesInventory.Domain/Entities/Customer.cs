namespace SalesInventory.Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }

    // One customer places many orders.
    public List<Order> Orders { get; set; } = new List<Order>();
}
