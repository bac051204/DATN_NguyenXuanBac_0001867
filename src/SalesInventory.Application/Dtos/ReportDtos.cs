namespace SalesInventory.Application.Dtos;

/// <summary>KPI tiles of the dashboard. Money from Completed sales orders only; inventory at average cost.</summary>
public record DashboardSummaryDto(
    DateOnly From,
    DateOnly To,
    decimal TotalRevenue,
    int OrderCount,
    decimal InventoryValue,
    int LowStockCount,
    List<LowStockProductDto> LowStockItems);

/// <summary>Revenue of one month ("yyyy-MM").</summary>
public record RevenueByPeriodDto(string Period, decimal Revenue, int OrderCount);

/// <summary>Revenue of one day (Vietnam date).</summary>
public record RevenueByDayDto(DateOnly Date, int OrderCount, decimal TotalRevenue);

/// <summary>Everything the invoice PDF needs, already resolved (no entities).</summary>
public record InvoiceDocumentDto(
    string StoreName,
    string Code,
    DateTime OrderDateUtc,
    string CustomerName,
    string Status,
    List<SalesOrderItemDto> Items,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TotalAmount);
