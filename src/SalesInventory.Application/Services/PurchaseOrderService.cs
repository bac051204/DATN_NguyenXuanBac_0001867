using Microsoft.Extensions.Logging;
using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Services;

public interface IPurchaseOrderService
{
    Task<List<PurchaseOrderDto>> GetAllAsync(CancellationToken ct = default);
    Task<PurchaseOrderDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PurchaseOrderDto> CreateAsync(CreatePurchaseOrderDto dto, CancellationToken ct = default);
    Task<PurchaseOrderDto> UpdateAsync(int id, UpdatePurchaseOrderDto dto, CancellationToken ct = default);
    Task<PurchaseOrderDto> ApproveAsync(int id, CancellationToken ct = default);
    Task<PurchaseOrderDto> CancelAsync(int id, bool isAdmin, CancellationToken ct = default);
}

public class PurchaseOrderService(
    IPurchaseOrderRepository orders,
    IRepository<Supplier> suppliers,
    IRepository<Product> products,
    IStockLedger ledger,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider clock,
    ILogger<PurchaseOrderService> logger) : IPurchaseOrderService
{
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);

    public async Task<List<PurchaseOrderDto>> GetAllAsync(CancellationToken ct = default) =>
        (await orders.GetAllWithDetailsAsync(ct)).Select(ToDto).ToList();

    public async Task<PurchaseOrderDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        ToDto(await FindAsync(id, ct));

    /// <summary>Creates a Draft order. Stock and StockMovements are NOT touched here (only on approval).</summary>
    public async Task<PurchaseOrderDto> CreateAsync(CreatePurchaseOrderDto dto, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow();
        var order = new PurchaseOrder
        {
            Code = await NextCodeAsync(now, ct),
            Status = PurchaseOrderStatus.Draft,
            CreatedByUserId = currentUser.UserId ?? throw new UnauthorizedException("Cần đăng nhập."),
            CreatedAt = now.UtcDateTime
        };
        await FillAsync(order, dto.SupplierId, dto.OrderDate, dto.Note, dto.Items, ct);

        await orders.AddAsync(order, ct);
        await unitOfWork.SaveChangesAsync(ct);
        logger.LogInformation("Created purchase order {Code} with total {TotalAmount}", order.Code, order.TotalAmount);
        return await GetByIdAsync(order.Id, ct);
    }

    public async Task<PurchaseOrderDto> UpdateAsync(int id, UpdatePurchaseOrderDto dto, CancellationToken ct = default)
    {
        var order = await FindAsync(id, ct);
        EnsureDraft(order, "sửa");
        order.Items.Clear();
        await FillAsync(order, dto.SupplierId, dto.OrderDate, dto.Note, dto.Items, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    /// <summary>
    /// Draft -> Approved: adds stock for every line, recalculates average cost and writes one
    /// Import StockMovement per line, all inside one transaction (FR-26).
    /// </summary>
    public async Task<PurchaseOrderDto> ApproveAsync(int id, CancellationToken ct = default)
    {
        await using var tx = await unitOfWork.BeginTransactionAsync(ct);
        try
        {
            var order = await FindAsync(id, ct);
            EnsureDraft(order, "duyệt");

            foreach (var item in order.Items)
                await ledger.RecordAsync(item.Product!, StockMovementType.Import, item.Quantity,
                    StockReferenceTypes.PurchaseOrder, order.Id, unitCost: item.UnitCost, ct: ct);

            order.Status = PurchaseOrderStatus.Approved;
            order.ApprovedAt = clock.GetUtcNow().UtcDateTime;
            order.ApprovedByUserId = currentUser.UserId;

            await unitOfWork.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            logger.LogInformation("Approved purchase order {Code}", order.Code);
        }
        catch
        {
            // CancellationToken.None: a cancelled request must not hide the original exception.
            await tx.RollbackAsync(CancellationToken.None);
            throw;
        }
        return await GetByIdAsync(id, ct);
    }

    /// <summary>
    /// Draft -> Cancelled: no stock change. Approved -> Cancelled (Admin only, FR-27): writes a reversing
    /// Adjustment (Reason = CancelImport) per line; refused if current stock is lower than the quantity to remove.
    /// </summary>
    public async Task<PurchaseOrderDto> CancelAsync(int id, bool isAdmin, CancellationToken ct = default)
    {
        await using var tx = await unitOfWork.BeginTransactionAsync(ct);
        try
        {
            var order = await FindAsync(id, ct);
            if (order.Status == PurchaseOrderStatus.Cancelled)
                throw new BusinessRuleException($"Phiếu nhập {order.Code} đã bị hủy trước đó.");

            if (order.Status == PurchaseOrderStatus.Approved)
            {
                if (!isAdmin)
                    throw new ForbiddenException("Chỉ Admin được hủy phiếu nhập đã duyệt.");
                foreach (var item in order.Items)
                    await ledger.RecordAsync(item.Product!, StockMovementType.Adjustment, -item.Quantity,
                        StockReferenceTypes.PurchaseOrder, order.Id, StockMovementReasons.CancelImport, item.UnitCost, ct);
            }

            order.Status = PurchaseOrderStatus.Cancelled;
            order.CancelledAt = clock.GetUtcNow().UtcDateTime;
            order.CancelledByUserId = currentUser.UserId;

            await unitOfWork.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch
        {
            // CancellationToken.None: a cancelled request must not hide the original exception.
            await tx.RollbackAsync(CancellationToken.None);
            throw;
        }
        return await GetByIdAsync(id, ct);
    }

    private async Task FillAsync(
        PurchaseOrder order, int supplierId, DateTime? orderDate, string? note,
        List<CreatePurchaseOrderItemDto> items, CancellationToken ct)
    {
        var supplier = await suppliers.GetByIdAsync(supplierId, ct)
                       ?? throw new NotFoundException($"Không tìm thấy nhà cung cấp {supplierId}.");
        if (!supplier.IsActive)
            throw new BusinessRuleException($"Nhà cung cấp '{supplier.Name}' đã ngừng hợp tác.");

        // One line per product (unique index); duplicate lines are merged.
        var lines = items.GroupBy(i => i.ProductId).ToList();
        if (lines.Any(g => g.Select(i => i.UnitCost).Distinct().Count() > 1))
            throw new InvalidInputException("Một sản phẩm xuất hiện nhiều dòng với đơn giá khác nhau.");
        if (lines.Sum(g => g.Sum(i => i.Quantity)) <= 0)
            throw new BusinessRuleException("Tổng số lượng nhập phải lớn hơn 0.");

        order.SupplierId = supplier.Id;
        order.Supplier = supplier;
        order.OrderDate = (orderDate ?? clock.GetUtcNow().ToOffset(VietnamOffset).DateTime).Date;
        order.Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        // One query for all products of the order (no N+1).
        var ids = lines.Select(g => g.Key).ToList();
        var byId = (await products.ListAsync(p => ids.Contains(p.Id), ct)).ToDictionary(p => p.Id);
        foreach (var line in lines)
        {
            if (!byId.TryGetValue(line.Key, out var product))
                throw new NotFoundException($"Không tìm thấy sản phẩm {line.Key}.");
            if (!product.IsActive)
                throw new BusinessRuleException($"Sản phẩm '{product.Name}' đã ngừng kinh doanh.");
            var quantity = line.Sum(i => i.Quantity);
            var unitCost = line.First().UnitCost;
            order.Items.Add(new PurchaseOrderItem
            {
                ProductId = product.Id,
                Product = product,
                Quantity = quantity,
                UnitCost = unitCost,
                LineTotal = quantity * unitCost
            });
        }
        // Never trust client totals.
        order.TotalAmount = order.Items.Sum(i => i.LineTotal);
    }

    private async Task<string> NextCodeAsync(DateTimeOffset now, CancellationToken ct)
    {
        var prefix = $"PN-{now.ToOffset(VietnamOffset):yyyyMMdd}-";
        var count = await orders.CountAsync(o => o.Code.StartsWith(prefix), ct);
        return $"{prefix}{count + 1:D4}";
    }

    private static void EnsureDraft(PurchaseOrder order, string action)
    {
        if (order.Status != PurchaseOrderStatus.Draft)
            throw new BusinessRuleException(
                $"Chỉ phiếu nhập ở trạng thái Nháp mới được {action}. Phiếu {order.Code} đang ở trạng thái {order.Status}.");
    }

    private async Task<PurchaseOrder> FindAsync(int id, CancellationToken ct) =>
        await orders.GetWithDetailsAsync(id, ct) ?? throw new NotFoundException($"Không tìm thấy phiếu nhập {id}.");

    private static PurchaseOrderDto ToDto(PurchaseOrder o) => new(
        o.Id, o.Code, o.SupplierId, o.Supplier?.Name ?? string.Empty, o.OrderDate, o.Status.ToString(), o.Note,
        o.TotalAmount, o.CreatedAt, o.ApprovedAt, o.CancelledAt,
        o.Items.OrderBy(i => i.Id).Select(i => new PurchaseOrderItemDto(
            i.Id, i.ProductId, i.Product?.Sku ?? string.Empty, i.Product?.Name ?? string.Empty,
            i.Quantity, i.UnitCost, i.LineTotal)).ToList());
}
