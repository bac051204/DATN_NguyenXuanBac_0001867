using FluentValidation;
using SalesInventory.Application.Dtos;

namespace SalesInventory.Application.Validators;

public class CreateSalesOrderDtoValidator : AbstractValidator<CreateSalesOrderDto>
{
    public const int MaxLines = 100;

    public CreateSalesOrderDtoValidator()
    {
        RuleFor(x => x.Items).NotEmpty().WithMessage("Đơn phải có ít nhất 1 sản phẩm.")
            .Must(items => items == null || items.Select(i => i.ProductId).Distinct().Count() <= MaxLines)
            .WithMessage($"Đơn tối đa {MaxLines} sản phẩm.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).GreaterThan(0).WithMessage("Mã sản phẩm không hợp lệ.");
            item.RuleFor(i => i.Quantity).InclusiveBetween(1, 9999).WithMessage("Số lượng phải từ 1 đến 9.999.");
        });
        RuleFor(x => x.DiscountAmount).GreaterThanOrEqualTo(0).WithMessage("Giảm giá không được âm.");
        RuleFor(x => x.CustomerId).GreaterThan(0).When(x => x.CustomerId.HasValue);
        RuleFor(x => x.Note).MaximumLength(500);
    }
}

public class CancelSalesOrderDtoValidator : AbstractValidator<CancelSalesOrderDto>
{
    public CancelSalesOrderDtoValidator()
    {
        // FR-BAN-15: reason of at least 5 characters.
        RuleFor(x => x.Reason).NotEmpty().MinimumLength(5).WithMessage("Lý do hủy phải có ít nhất 5 ký tự.")
            .MaximumLength(500);
    }
}
