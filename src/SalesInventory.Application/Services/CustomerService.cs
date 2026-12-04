using AutoMapper;
using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Services;

public interface ICustomerService
{
    Task<PagedResult<CustomerDto>> GetPageAsync(string? search, int page, int pageSize, CancellationToken ct = default);
    Task<CustomerDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CustomerDto> CreateAsync(CreateCustomerDto dto, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateCustomerDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public class CustomerService(
    ICustomerRepository customers,
    IRepository<SalesOrder> salesOrders,
    IMapper mapper,
    TimeProvider clock) : ICustomerService
{
    public const int MaxPageSize = 100;

    public async Task<PagedResult<CustomerDto>> GetPageAsync(string? search, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        var (items, total) = await customers.SearchAsync(search, page, pageSize, ct);
        return new PagedResult<CustomerDto>(items.Select(mapper.Map<CustomerDto>).ToList(), total, page, pageSize);
    }

    public async Task<CustomerDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        mapper.Map<CustomerDto>(await FindAsync(id, ct));

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto, CancellationToken ct = default)
    {
        await EnsurePhoneAvailableAsync(dto.Phone, null, ct);
        var customer = mapper.Map<Customer>(dto);
        customer.CreatedAt = clock.GetUtcNow().UtcDateTime;
        await customers.AddAsync(customer, ct);
        await customers.SaveChangesAsync(ct);
        return mapper.Map<CustomerDto>(customer);
    }

    public async Task UpdateAsync(int id, UpdateCustomerDto dto, CancellationToken ct = default)
    {
        var customer = await FindAsync(id, ct);
        await EnsurePhoneAvailableAsync(dto.Phone, id, ct);
        mapper.Map(dto, customer);
        await customers.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var customer = await FindAsync(id, ct);
        if (await salesOrders.AnyAsync(o => o.CustomerId == id, ct))
            throw new BusinessRuleException($"Không thể xóa khách hàng '{customer.FullName}' vì đã có đơn bán.");
        customers.Delete(customer);
        await customers.SaveChangesAsync(ct);
    }

    private async Task<Customer> FindAsync(int id, CancellationToken ct) =>
        await customers.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Không tìm thấy khách hàng {id}.");

    private async Task EnsurePhoneAvailableAsync(string phone, int? excludeId, CancellationToken ct)
    {
        if (await customers.AnyAsync(c => c.Phone == phone && c.Id != excludeId, ct))
            throw new BusinessRuleException($"Số điện thoại '{phone}' đã thuộc về khách hàng khác.");
    }
}
