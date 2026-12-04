namespace SalesInventory.Application.Dtos;

/// <summary>Client sends only product ids and quantities; prices come from the products (FR-BAN-08).</summary>
public record CreateSalesOrderItemDto(int ProductId, int Quantity);

public record CreateSalesOrderDto(int? CustomerId, decimal DiscountAmount, string? Note, List<CreateSalesOrderItemDto> Items);

public record CancelSalesOrderDto(string Reason);

public record SalesOrderItemDto(int Id, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public record SalesOrderDto(
    int Id,
    string Code,
    int? CustomerId,
    string CustomerName,
    DateTime OrderDate,
    string Status,
    string? Note,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TotalAmount,
    string? CreatedByUserId,
    DateTime? CompletedAt,
    DateTime? CancelledAt,
    string? CancelReason,
    List<SalesOrderItemDto> Items);

/// <summary>Stock after the sale is at or below the product's ReorderLevel (FR-BAN-10): warn, do not block.</summary>
public record LowStockWarningDto(int ProductId, string ProductName, int StockQuantity, int ReorderLevel);

/// <summary>Response of POST /api/sales-orders: the order plus non-blocking low-stock warnings.</summary>
public record CreateSalesOrderResultDto(SalesOrderDto Order, List<LowStockWarningDto> LowStockWarnings);

/// <summary>One line that cannot be sold, listed in the 409 response (FR-BAN-11).</summary>
public record StockShortageDto(int ProductId, string ProductName, int Requested, int Available);
