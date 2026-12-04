using SalesInventory.Application.Common;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Services;

/// <summary>
/// The only place allowed to change Products.StockQuantity. Every change also adds a StockMovement
/// with QuantityAfter; the caller saves both in one SaveChanges / transaction (database-design.md 4.2).
/// </summary>
public interface IStockLedger
{
    Task<StockMovement> RecordAsync(
        Product product,
        StockMovementType type,
        int quantity,
        string referenceType,
        int? referenceId,
        string? reason = null,
        decimal? unitCost = null,
        CancellationToken ct = default);
}

public class StockLedger(IRepository<StockMovement> movements, ICurrentUser currentUser, TimeProvider clock) : IStockLedger
{
    public async Task<StockMovement> RecordAsync(
        Product product,
        StockMovementType type,
        int quantity,
        string referenceType,
        int? referenceId,
        string? reason = null,
        decimal? unitCost = null,
        CancellationToken ct = default)
    {
        if (quantity == 0)
            throw new InvalidOperationException("A stock movement must change the quantity.");
        if (type == StockMovementType.Import && quantity < 0 || type == StockMovementType.Sale && quantity > 0)
            throw new InvalidOperationException($"Wrong sign for a {type} movement: {quantity}.");
        if (type == StockMovementType.Adjustment && string.IsNullOrWhiteSpace(reason))
            throw new InvalidInputException("Điều chỉnh tồn kho phải có lý do.");

        var after = product.StockQuantity + quantity;
        // Stock can never go negative (FR-BAN-13).
        if (after < 0)
            throw new BusinessRuleException(
                $"Không đủ tồn kho cho '{product.Name}' (còn {product.StockQuantity}, cần {-quantity}).");

        // Weighted average cost (FR-26): recalculated on every Import, in the same transaction.
        // Cancelling an approved import (CancelImport, negative quantity) runs the same formula backwards,
        // so the cost returns to its pre-import value. If goods were sold in between the result is an
        // approximation; it is skipped when it would be negative or when no stock is left.
        var revaluates = type == StockMovementType.Import
                         || type == StockMovementType.Adjustment && reason == StockMovementReasons.CancelImport;
        if (revaluates && unitCost is { } cost && after > 0)
        {
            var averageCost = (product.StockQuantity * product.AverageCost + quantity * cost) / after;
            if (averageCost >= 0)
                product.AverageCost = Math.Round(averageCost, 2, MidpointRounding.AwayFromZero);
        }

        product.StockQuantity = after;
        var movement = new StockMovement
        {
            Product = product,
            ProductId = product.Id,
            MovementType = type,
            Quantity = quantity,
            QuantityAfter = after,
            ReferenceType = referenceType,
            ReferenceId = referenceId,
            Reason = reason,
            UnitCost = unitCost,
            CreatedByUserId = currentUser.UserId,
            CreatedAtUtc = clock.GetUtcNow().UtcDateTime
        };
        await movements.AddAsync(movement, ct);
        return movement;
    }
}
