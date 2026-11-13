namespace SalesInventory.Domain.Entities;

public enum OrderStatus
{
    Completed,
    Cancelled
}

public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public OrderStatus Status { get; set; }

    // Null = walk-in customer ("Khách lẻ").
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    public decimal Total => Items.Sum(i => i.UnitPrice * i.Quantity);
}
