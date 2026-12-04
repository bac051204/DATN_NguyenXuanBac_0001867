using FluentValidation;
using SalesInventory.Application.Dtos;

namespace SalesInventory.Application.Validators;

internal static class SupplierRules
{
    // Vietnamese phone: leading 0, then 9-10 digits (mobile 10 digits, landline 11 digits).
    public const string PhonePattern = @"^0\d{9,10}$";
    public const string CodePattern = @"^[A-Z0-9-]{3,20}$";
}

public class CreateSupplierDtoValidator : AbstractValidator<CreateSupplierDto>
{
    public CreateSupplierDtoValidator()
    {
        RuleFor(x => x.Code).NotEmpty().WithMessage("Mã nhà cung cấp là bắt buộc.")
            .Matches(SupplierRules.CodePattern).WithMessage("Mã nhà cung cấp gồm 3-20 ký tự A-Z, 0-9 hoặc '-'.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Tên nhà cung cấp là bắt buộc.")
            .MaximumLength(200).WithMessage("Tên nhà cung cấp tối đa 200 ký tự.");
        RuleFor(x => x.Phone).NotEmpty().WithMessage("Số điện thoại là bắt buộc.")
            .Matches(SupplierRules.PhonePattern).WithMessage("Số điện thoại không đúng định dạng Việt Nam.");
        RuleFor(x => x.Email).EmailAddress().WithMessage("Email không hợp lệ.").MaximumLength(254)
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.ContactPerson).MaximumLength(100);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

public class UpdateSupplierDtoValidator : AbstractValidator<UpdateSupplierDto>
{
    public UpdateSupplierDtoValidator()
    {
        RuleFor(x => new CreateSupplierDto(x.Code, x.Name, x.ContactPerson, x.Phone, x.Email, x.Address))
            .SetValidator(new CreateSupplierDtoValidator())
            .OverridePropertyName(string.Empty);
    }
}
