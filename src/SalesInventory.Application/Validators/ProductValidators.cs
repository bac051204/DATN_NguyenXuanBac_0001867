using FluentValidation;
using SalesInventory.Application.Dtos;

namespace SalesInventory.Application.Validators;

public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductDtoValidator()
    {
        RuleFor(x => x.Sku).NotEmpty().WithMessage("SKU là bắt buộc.")
            .Matches(@"^[A-Z0-9-]{3,32}$").WithMessage("SKU gồm 3-32 ký tự A-Z, 0-9 hoặc '-'.");
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0).WithMessage("Tồn đầu kỳ không được âm.");
        RuleFor(x => x.ReorderLevel).GreaterThanOrEqualTo(0).WithMessage("Ngưỡng tồn tối thiểu không được âm.");
        Include(new ProductFieldsValidator<CreateProductDto>(
            x => x.Name, x => x.PurchasePrice, x => x.SalePrice, x => x.CategoryId, x => x.Unit, x => x.Description));
    }
}

public class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
{
    public UpdateProductDtoValidator()
    {
        RuleFor(x => x.ReorderLevel).GreaterThanOrEqualTo(0).WithMessage("Ngưỡng tồn tối thiểu không được âm.");
        Include(new ProductFieldsValidator<UpdateProductDto>(
            x => x.Name, x => x.PurchasePrice, x => x.SalePrice, x => x.CategoryId, x => x.Unit, x => x.Description));
    }
}

/// <summary>Rules shared by create and update.</summary>
internal class ProductFieldsValidator<T> : AbstractValidator<T>
{
    public ProductFieldsValidator(
        Func<T, string> name, Func<T, decimal> purchasePrice, Func<T, decimal> salePrice,
        Func<T, int> categoryId, Func<T, string> unit, Func<T, string?> description)
    {
        RuleFor(x => name(x)).NotEmpty().WithMessage("Tên sản phẩm là bắt buộc.")
            .MaximumLength(200).WithMessage("Tên sản phẩm tối đa 200 ký tự.").OverridePropertyName("Name");
        RuleFor(x => purchasePrice(x)).GreaterThanOrEqualTo(0).WithMessage("Giá nhập không được âm.")
            .OverridePropertyName("PurchasePrice");
        RuleFor(x => salePrice(x)).GreaterThan(0).WithMessage("Giá bán phải lớn hơn 0.")
            .GreaterThanOrEqualTo(x => purchasePrice(x)).WithMessage("Giá bán không được nhỏ hơn giá nhập.")
            .OverridePropertyName("SalePrice");
        RuleFor(x => categoryId(x)).GreaterThan(0).WithMessage("Phải chọn danh mục.").OverridePropertyName("CategoryId");
        RuleFor(x => unit(x)).NotEmpty().WithMessage("Đơn vị tính là bắt buộc.")
            .MaximumLength(20).OverridePropertyName("Unit");
        RuleFor(x => description(x)).MaximumLength(2000).OverridePropertyName("Description");
    }
}

public class AdjustStockDtoValidator : AbstractValidator<AdjustStockDto>
{
    public AdjustStockDtoValidator()
    {
        RuleFor(x => x.Delta).NotEqual(0).WithMessage("Số lượng điều chỉnh phải khác 0.");
        RuleFor(x => x.Reason).NotEmpty().WithMessage("Phải nhập lý do điều chỉnh.").MaximumLength(500);
    }
}
