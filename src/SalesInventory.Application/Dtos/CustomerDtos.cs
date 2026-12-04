using System.ComponentModel.DataAnnotations;

namespace SalesInventory.Application.Dtos;

public record CustomerDto(int Id, string FullName, string Phone, string? Email, string? Address, DateTime CreatedAt);

public record CreateCustomerDto(
    [Required(ErrorMessage = "Họ tên là bắt buộc."), MaxLength(100)] string FullName,
    [Required(ErrorMessage = "Số điện thoại là bắt buộc."), RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại không đúng định dạng Việt Nam.")] string Phone,
    [EmailAddress(ErrorMessage = "Email không hợp lệ."), MaxLength(254)] string? Email,
    [MaxLength(500)] string? Address);

public record UpdateCustomerDto(
    [Required(ErrorMessage = "Họ tên là bắt buộc."), MaxLength(100)] string FullName,
    [Required(ErrorMessage = "Số điện thoại là bắt buộc."), RegularExpression(@"^0\d{9,10}$", ErrorMessage = "Số điện thoại không đúng định dạng Việt Nam.")] string Phone,
    [EmailAddress(ErrorMessage = "Email không hợp lệ."), MaxLength(254)] string? Email,
    [MaxLength(500)] string? Address);
