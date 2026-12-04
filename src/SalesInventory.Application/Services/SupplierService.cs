using AutoMapper;
using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Services;

public interface ISupplierService
{
    Task<List<SupplierDto>> GetAllAsync(CancellationToken ct = default);
    Task<SupplierDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<SupplierDto> CreateAsync(CreateSupplierDto dto, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateSupplierDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public class SupplierService(
    IRepository<Supplier> suppliers,
    IRepository<PurchaseOrder> purchaseOrders,
    IMapper mapper,
    TimeProvider clock) : ISupplierService
{
    public async Task<List<SupplierDto>> GetAllAsync(CancellationToken ct = default) =>
        (await suppliers.GetAllAsync(ct)).OrderBy(s => s.Code).Select(mapper.Map<SupplierDto>).ToList();

    public async Task<SupplierDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        mapper.Map<SupplierDto>(await FindAsync(id, ct));

    public async Task<SupplierDto> CreateAsync(CreateSupplierDto dto, CancellationToken ct = default)
    {
        await EnsureCodeAvailableAsync(dto.Code, null, ct);
        var supplier = mapper.Map<Supplier>(dto);
        supplier.CreatedAt = clock.GetUtcNow().UtcDateTime;
        await suppliers.AddAsync(supplier, ct);
        await suppliers.SaveChangesAsync(ct);
        return mapper.Map<SupplierDto>(supplier);
    }

    public async Task UpdateAsync(int id, UpdateSupplierDto dto, CancellationToken ct = default)
    {
        var supplier = await FindAsync(id, ct);
        await EnsureCodeAvailableAsync(dto.Code, id, ct);
        mapper.Map(dto, supplier);
        await suppliers.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var supplier = await FindAsync(id, ct);
        // FR-19: a supplier with purchase orders cannot be deleted; set IsActive = false instead.
        if (await purchaseOrders.AnyAsync(p => p.SupplierId == id, ct))
            throw new BusinessRuleException(
                $"Không thể xóa nhà cung cấp '{supplier.Name}' vì đã có đơn nhập. Hãy chuyển sang 'Ngừng hợp tác'.");
        suppliers.Delete(supplier);
        await suppliers.SaveChangesAsync(ct);
    }

    private async Task<Supplier> FindAsync(int id, CancellationToken ct) =>
        await suppliers.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Không tìm thấy nhà cung cấp {id}.");

    private async Task EnsureCodeAvailableAsync(string code, int? excludeId, CancellationToken ct)
    {
        if (await suppliers.AnyAsync(s => s.Code == code && s.Id != excludeId, ct))
            throw new BusinessRuleException($"Mã nhà cung cấp '{code}' đã tồn tại.");
    }
}
