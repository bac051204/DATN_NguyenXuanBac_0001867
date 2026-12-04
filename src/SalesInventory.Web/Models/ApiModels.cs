namespace SalesInventory.Web.Models;

// Client-side copies of the API's JSON shapes. The Web project talks to the API only over HTTP,
// so it does not reference the Application project.

public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize, int TotalPages);

public record LoginResult(string Token, DateTime ExpiresAt);

public record CategoryDto(int Id, string Name, string? Description);

public record ProductDto(
    int Id, string Sku, string Name, string? Description, string Unit, decimal SalePrice, int StockQuantity,
    int CategoryId, string? CategoryName, bool IsActive, int ReorderLevel);

public record ProductPricingDto(int Id, decimal PurchasePrice, decimal AverageCost);

public record LowStockProductDto(int Id, string Name, string Sku, int StockQuantity, int ReorderLevel, int Shortage);

public record SupplierDto(int Id, string Code, string Name, string? ContactPerson, string Phone, string? Email, string? Address, bool IsActive, DateTime CreatedAt);

public record CustomerDto(int Id, string FullName, string Phone, string? Email, string? Address, DateTime CreatedAt);

public record PurchaseOrderItemDto(int Id, int ProductId, string ProductSku, string ProductName, int Quantity, decimal UnitCost, decimal LineTotal);

public record PurchaseOrderDto(
    int Id, string Code, int SupplierId, string SupplierName, DateTime OrderDate, string Status, string? Note,
    decimal TotalAmount, DateTime CreatedAt, DateTime? ApprovedAt, DateTime? CancelledAt, List<PurchaseOrderItemDto> Items);

public record CreatePurchaseOrderItemRequest(int ProductId, int Quantity, decimal UnitCost);
public record CreatePurchaseOrderRequest(int SupplierId, DateTime? OrderDate, string? Note, List<CreatePurchaseOrderItemRequest> Items);

public record SalesOrderItemDto(int Id, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public record SalesOrderDto(
    int Id, string Code, int? CustomerId, string CustomerName, DateTime OrderDate, string Status, string? Note,
    decimal Subtotal, decimal DiscountAmount, decimal TotalAmount, string? CreatedByUserId, DateTime? CompletedAt,
    DateTime? CancelledAt, string? CancelReason, List<SalesOrderItemDto> Items);

public record LowStockWarningDto(int ProductId, string ProductName, int StockQuantity, int ReorderLevel);
public record CreateSalesOrderResult(SalesOrderDto Order, List<LowStockWarningDto> LowStockWarnings);
public record CreateSalesOrderItemRequest(int ProductId, int Quantity);
public record CreateSalesOrderRequest(int? CustomerId, decimal DiscountAmount, string? Note, List<CreateSalesOrderItemRequest> Items);

public record CreateProductRequest(
    string Sku, string Name, decimal PurchasePrice, decimal SalePrice, int StockQuantity, int CategoryId,
    string? Description, string Unit, int ReorderLevel);

public record UpdateProductRequest(
    string Name, decimal PurchasePrice, decimal SalePrice, int CategoryId, string? Description, string Unit,
    bool IsActive, int ReorderLevel);

public record DashboardSummaryDto(DateOnly From, DateOnly To, decimal TotalRevenue, int OrderCount, decimal InventoryValue,
    int LowStockCount, List<LowStockProductDto> LowStockItems);

public record RevenueByPeriodDto(string Period, decimal Revenue, int OrderCount);

public record ChatMessageDto(string Role, string Content, DateTime CreatedAt);
public record ChatConversationDto(int Id, string Title, DateTime UpdatedAt);
