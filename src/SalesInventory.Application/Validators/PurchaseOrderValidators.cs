using FluentValidation;
using SalesInventory.Application.Dtos;

namespace SalesInventory.Application.Validators;

public class CreatePurchaseOrderItemDtoValidator : AbstractValidator<CreatePurchaseOrderItemDto>
{
    public CreatePurchaseOrderItemDtoValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("Mã sản phẩm không hợp lệ.");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("Số lượng nhập phải lớn hơn 0.");
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0).WithMessage("Đơn giá nhập không được âm.");
    }
}

public class CreatePurchaseOrderDtoValidator : AbstractValidator<CreatePurchaseOrderDto>
{
    public CreatePurchaseOrderDtoValidator()
    {
        RuleFor(x => x.SupplierId).GreaterThan(0).WithMessage("Phải chọn nhà cung cấp.");
        RuleFor(x => x.Note).MaximumLength(500);
        RuleFor(x => x.Items).NotEmpty().WithMessage("Phiếu nhập phải có ít nhất một dòng hàng.");
        RuleForEach(x => x.Items).SetValidator(new CreatePurchaseOrderItemDtoValidator());
    }
}

public class UpdatePurchaseOrderDtoValidator : AbstractValidator<UpdatePurchaseOrderDto>
{
    public UpdatePurchaseOrderDtoValidator()
    {
        RuleFor(x => x.SupplierId).GreaterThan(0).WithMessage("Phải chọn nhà cung cấp.");
        RuleFor(x => x.Note).MaximumLength(500);
        RuleFor(x => x.Items).NotEmpty().WithMessage("Phiếu nhập phải có ít nhất một dòng hàng.");
        RuleForEach(x => x.Items).SetValidator(new CreatePurchaseOrderItemDtoValidator());
    }
}
