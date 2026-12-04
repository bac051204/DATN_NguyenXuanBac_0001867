using Microsoft.Extensions.Logging;
using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Services;

public interface ISalesOrderService
{
    Task<PagedResult<SalesOrderDto>> GetPageAsync(bool isAdmin, int page, int pageSize, CancellationToken ct = default);
    Task<SalesOrderDto> GetByIdAsync(int id, bool isAdmin, CancellationToken ct = default);
    Task<CreateSalesOrderResultDto> CreateAsync(CreateSalesOrderDto dto, CancellationToken ct = default);
    Task<SalesOrderDto> CancelAsync(int id, CancelSalesOrderDto dto, CancellationToken ct = default);
}

/// <summary>
/// The single sales-order use case: check stock, deduct stock, save the order and its Sale movements
/// atomically (one transaction), and report low-stock warnings.
/// </summary>
public class SalesOrderService(
    ISalesOrderRepository orders,
    IRepository<Product> products,
    IRepository<Customer> customers,
    IStockLedger ledger,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider clock,
    ILogger<SalesOrderService> logger) : ISalesOrderService
{
    public const string WalkInCustomer = "Khách lẻ";
    private const int MaxPageSize = 100;
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    public async Task<PagedResult<SalesOrderDto>> GetPageAsync(bool isAdmin, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        // FR-BAN-22: sales staff only see the orders they created.
        var (items, total) = await orders.GetPageAsync(isAdmin ? null : currentUser.UserId, page, pageSize, ct);
        return new PagedResult<SalesOrderDto>(items.Select(ToDto).ToList(), total, page, pageSize);
    }

    public async Task<SalesOrderDto> GetByIdAsync(int id, bool isAdmin, CancellationToken ct = default)
    {
        var order = await FindAsync(id, ct);
        if (!isAdmin && order.CreatedByUserId != currentUser.UserId)
            throw new ForbiddenException("Bạn chỉ được xem đơn bán do mình lập.");
        return ToDto(order);
    }

    public async Task<CreateSalesOrderResultDto> CreateAsync(CreateSalesOrderDto dto, CancellationToken ct = default)
    {
        // Merge duplicate product lines so the stock check is exact (FR-BAN-05).
        var lines = dto.Items
            .GroupBy(i => i.ProductId)
            .Select(g => (ProductId: g.Key, Quantity: g.Sum(i => i.Quantity)))
            .ToList();

        Customer? customer = null;
        if (dto.CustomerId is { } customerId)
            customer = await customers.GetByIdAsync(customerId, ct)
                       ?? throw new NotFoundException($"Không tìm thấy khách hàng {customerId}.");

        // One query for all products of the order (no N+1).
        var ids = lines.Select(l => l.ProductId).ToList();
        var byId = (await products.ListAsync(p => ids.Contains(p.Id), ct)).ToDictionary(p => p.Id);
        foreach (var line in lines)
        {
            if (!byId.TryGetValue(line.ProductId, out var product))
                throw new NotFoundException($"Không tìm thấy sản phẩm {line.ProductId}.");
            if (!product.IsActive)
                throw new BusinessRuleException($"Sản phẩm '{product.Name}' đã ngừng kinh doanh.");
        }

        // 1) Check ALL lines before touching anything, and report every short line (FR-BAN-11).
        var shortages = lines
            .Where(l => byId[l.ProductId].StockQuantity < l.Quantity)
            .Select(l => new StockShortageDto(l.ProductId, byId[l.ProductId].Name, l.Quantity, byId[l.ProductId].StockQuantity))
            .ToList();
        if (shortages.Count > 0)
            throw new InsufficientStockException(shortages);

        var now = clock.GetUtcNow();
        var order = new SalesOrder
        {
            Code = await NextCodeAsync(now, ct),
            Customer = customer,
            CustomerId = customer?.Id,
            OrderDate = now.UtcDateTime,
            Status = SalesOrderStatus.Completed,
            CompletedAt = now.UtcDateTime,
            Note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim(),
            CreatedByUserId = currentUser.UserId
        };
        foreach (var line in lines)
        {
            var product = byId[line.ProductId];
            order.Items.Add(new SalesOrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = line.Quantity,
                UnitPrice = product.SalePrice,
                LineTotal = line.Quantity * product.SalePrice,
                UnitCost = product.AverageCost
            });
        }
        // Money is computed on the server only: Total = sum(LineTotal) - Discount, never negative.
        order.Subtotal = order.Items.Sum(i => i.LineTotal);
        if (dto.DiscountAmount > order.Subtotal)
            throw new InvalidInputException(
                $"Giảm giá ({dto.DiscountAmount:N0}) vượt tổng tiền hàng ({order.Subtotal:N0}).");
        order.DiscountAmount = dto.DiscountAmount;
        order.TotalAmount = order.Subtotal - order.DiscountAmount;

        // 2) Save order + deduct stock + Sale movements atomically. Two SaveChanges are needed because the
        // movements reference the new order Id, so they run inside one explicit transaction (FR-BAN-14).
        await using var tx = await unitOfWork.BeginTransactionAsync(ct);
        try
        {
            await orders.AddAsync(order, ct);
            await unitOfWork.SaveChangesAsync(ct);

            foreach (var line in lines)
                await ledger.RecordAsync(byId[line.ProductId], StockMovementType.Sale, -line.Quantity,
                    StockReferenceTypes.SalesOrder, order.Id, ct: ct);

            await unitOfWork.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch
        {
            // Roll back, then rethrow so the middleware maps it (409 for stock/concurrency, 500 otherwise).
            // CancellationToken.None: a cancelled request must not hide the original exception.
            await tx.RollbackAsync(CancellationToken.None);
            throw;
        }

        // 3) Low-stock warnings (FR-BAN-10): informative only, never block the sale.
        var warnings = byId.Values
            .Where(p => p.ReorderLevel > 0 && p.StockQuantity <= p.ReorderLevel)
            .Select(p => new LowStockWarningDto(p.Id, p.Name, p.StockQuantity, p.ReorderLevel))
            .ToList();
        foreach (var w in warnings)
            logger.LogWarning("Low stock after sale {Code}: product {ProductId} has {Stock} (reorder level {ReorderLevel})",
                order.Code, w.ProductId, w.StockQuantity, w.ReorderLevel);

        logger.LogInformation("Created sales order {Code} with total {TotalAmount}", order.Code, order.TotalAmount);
        return new CreateSalesOrderResultDto(ToDto(order), warnings);
    }

    /// <summary>Admin only (FR-BAN-15): returns stock with a reversing Adjustment (Reason = CancelSale).</summary>
    public async Task<SalesOrderDto> CancelAsync(int id, CancelSalesOrderDto dto, CancellationToken ct = default)
    {
        await using var tx = await unitOfWork.BeginTransactionAsync(ct);
        try
        {
            var order = await FindAsync(id, ct);
            if (order.Status != SalesOrderStatus.Completed)
                throw new BusinessRuleException($"Đơn {order.Code} không ở trạng thái Hoàn tất nên không hủy được.");

            var ids = order.Items.Select(i => i.ProductId).ToList();
            var byId = (await products.ListAsync(p => ids.Contains(p.Id), ct)).ToDictionary(p => p.Id);
            foreach (var item in order.Items)
                await ledger.RecordAsync(byId[item.ProductId], StockMovementType.Adjustment, item.Quantity,
                    StockReferenceTypes.SalesOrder, order.Id, StockMovementReasons.CancelSale, ct: ct);

            order.Status = SalesOrderStatus.Cancelled;
            order.CancelledAt = clock.GetUtcNow().UtcDateTime;
            order.CancelledByUserId = currentUser.UserId;
            order.CancelReason = dto.Reason.Trim();

            await unitOfWork.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return ToDto(order);
        }
        catch
        {
            // CancellationToken.None: a cancelled request must not hide the original exception.
            await tx.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private async Task<string> NextCodeAsync(DateTimeOffset now, CancellationToken ct)
    {
        var prefix = $"HD-{now.ToOffset(VietnamOffset):yyyyMMdd}-";
        var count = await orders.CountAsync(o => o.Code.StartsWith(prefix), ct);
        return $"{prefix}{count + 1:D4}";
    }

    private async Task<SalesOrder> FindAsync(int id, CancellationToken ct) =>
        await orders.GetWithDetailsAsync(id, ct) ?? throw new NotFoundException($"Không tìm thấy đơn bán {id}.");

    private static SalesOrderDto ToDto(SalesOrder o) => new(
        o.Id, o.Code, o.CustomerId, o.Customer?.FullName ?? WalkInCustomer, o.OrderDate, o.Status.ToString(), o.Note,
        o.Subtotal, o.DiscountAmount, o.TotalAmount, o.CreatedByUserId, o.CompletedAt, o.CancelledAt, o.CancelReason,
        o.Items.OrderBy(i => i.Id).Select(i => new SalesOrderItemDto(
            i.Id, i.ProductId, i.ProductName, i.Quantity, i.UnitPrice, i.LineTotal)).ToList());
}
