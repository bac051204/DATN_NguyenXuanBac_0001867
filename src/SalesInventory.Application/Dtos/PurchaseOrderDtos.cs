namespace SalesInventory.Application.Dtos;

public record CreatePurchaseOrderItemDto(int ProductId, int Quantity, decimal UnitCost);

/// <summary>Client sends only ids, quantities and unit costs; totals are computed on the server.</summary>
public record CreatePurchaseOrderDto(int SupplierId, DateTime? OrderDate, string? Note, List<CreatePurchaseOrderItemDto> Items);

/// <summary>Same shape as create; only Draft orders can be updated (FR-25).</summary>
public record UpdatePurchaseOrderDto(int SupplierId, DateTime? OrderDate, string? Note, List<CreatePurchaseOrderItemDto> Items);

public record PurchaseOrderItemDto(
    int Id, int ProductId, string ProductSku, string ProductName, int Quantity, decimal UnitCost, decimal LineTotal);

public record PurchaseOrderDto(
    int Id,
    string Code,
    int SupplierId,
    string SupplierName,
    DateTime OrderDate,
    string Status,
    string? Note,
    decimal TotalAmount,
    DateTime CreatedAt,
    DateTime? ApprovedAt,
    DateTime? CancelledAt,
    List<PurchaseOrderItemDto> Items);
