using AutoMapper;
using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Repositories;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Services;

public class ProductService(
    IProductRepository products,
    IRepository<Category> categories,
    IRepository<StockMovement> movements,
    IRepository<PurchaseOrderItem> purchaseItems,
    IRepository<SalesOrderItem> salesItems,
    IStockLedger ledger,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IProductService
{
    public Task<PagedResult<ProductDto>> SearchAsync(ProductQueryParameters query, CancellationToken ct = default) =>
        products.SearchAsync(query, ct);

    public async Task<ProductPricingDto> GetPricingAsync(int id, CancellationToken ct = default)
    {
        var p = await FindAsync(id, ct);
        return new ProductPricingDto(p.Id, p.PurchasePrice, p.AverageCost);
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        mapper.Map<ProductDto>(await products.GetByIdWithCategoryAsync(id, ct)
                               ?? throw new NotFoundException($"Không tìm thấy sản phẩm {id}."));

    public Task<List<LowStockProductDto>> GetLowStockAsync(CancellationToken ct = default) =>
        products.GetLowStockAsync(ct);

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken ct = default)
    {
        await EnsureSkuAvailableAsync(dto.Sku, ct);
        await EnsureCategoryExistsAsync(dto.CategoryId, ct);

        var product = mapper.Map<Product>(dto);
        product.AverageCost = dto.PurchasePrice;
        await products.AddAsync(product, ct);

        // Opening stock goes through the ledger like any other movement (database-design.md 4.3).
        if (dto.StockQuantity > 0)
            await ledger.RecordAsync(product, StockMovementType.Adjustment, dto.StockQuantity,
                StockReferenceTypes.StockCount, null, StockMovementReasons.OpeningBalance, dto.PurchasePrice, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetByIdAsync(product.Id, ct);
    }

    public async Task UpdateAsync(int id, UpdateProductDto dto, CancellationToken ct = default)
    {
        var product = await FindAsync(id, ct);
        await EnsureCategoryExistsAsync(dto.CategoryId, ct);
        mapper.Map(dto, product);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await FindAsync(id, ct);
        // Products with any history are kept (FR-13); deactivate them instead.
        if (await salesItems.AnyAsync(i => i.ProductId == id, ct) ||
            await purchaseItems.AnyAsync(i => i.ProductId == id, ct) ||
            await movements.AnyAsync(m => m.ProductId == id, ct))
            throw new BusinessRuleException(
                $"Không thể xóa '{product.Name}' vì đã có giao dịch hoặc lịch sử kho. Hãy chuyển sang 'Ngừng kinh doanh'.");

        products.Delete(product);
        await unitOfWork.SaveChangesAsync(ct);
    }

    /// <summary>Manual adjustment (Admin, FR-41): one Adjustment movement; stock can never go negative.</summary>
    public async Task<ProductDto> AdjustStockAsync(int id, int delta, string reason, CancellationToken ct = default)
    {
        var product = await FindAsync(id, ct);
        await ledger.RecordAsync(product, StockMovementType.Adjustment, delta,
            StockReferenceTypes.StockCount, null, reason.Trim(), ct: ct);
        await unitOfWork.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    private async Task<Product> FindAsync(int id, CancellationToken ct) =>
        await products.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Không tìm thấy sản phẩm {id}.");

    private async Task EnsureSkuAvailableAsync(string sku, CancellationToken ct)
    {
        var normalized = sku.Trim().ToUpper();
        if (await products.AnyAsync(p => p.Sku.ToUpper() == normalized, ct))
            throw new BusinessRuleException($"SKU '{sku}' đã tồn tại.");
    }

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken ct)
    {
        if (!await categories.AnyAsync(c => c.Id == categoryId, ct))
            throw new BusinessRuleException($"Danh mục {categoryId} không tồn tại.");
    }
}
