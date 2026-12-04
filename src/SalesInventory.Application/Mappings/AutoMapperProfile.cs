using AutoMapper;
using SalesInventory.Application.Dtos;
using SalesInventory.Domain.Entities;

namespace SalesInventory.Application.Mappings;

/// <summary>Entity &lt;-&gt; DTO mappings. Ids, timestamps and stock are never mapped from client input.</summary>
public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Supplier, SupplierDto>();
        CreateMap<CreateSupplierDto, Supplier>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());
        CreateMap<UpdateSupplierDto, Supplier>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore());

        CreateMap<Customer, CustomerDto>();
        CreateMap<CreateCustomerDto, Customer>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.SalesOrders, o => o.Ignore());
        CreateMap<UpdateCustomerDto, Customer>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.SalesOrders, o => o.Ignore());

        CreateMap<Product, ProductDto>()
            .ForCtorParam(nameof(ProductDto.CategoryName), o => o.MapFrom(s => s.Category != null ? s.Category.Name : null));
        // Stock, cost and identity fields are never taken from client input.
        CreateMap<CreateProductDto, Product>()
            .ForMember(d => d.Sku, o => o.MapFrom(s => s.Sku.Trim()))
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()))
            .ForMember(d => d.StockQuantity, o => o.Ignore())
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.AverageCost, o => o.Ignore())
            .ForMember(d => d.ImageUrl, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore());
        CreateMap<UpdateProductDto, Product>()
            .ForMember(d => d.ImageUrl, o => o.Ignore())
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()))
            .ForMember(d => d.Sku, o => o.Ignore())
            .ForMember(d => d.StockQuantity, o => o.Ignore())
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.AverageCost, o => o.Ignore())
            .ForMember(d => d.Category, o => o.Ignore());
    }
}
