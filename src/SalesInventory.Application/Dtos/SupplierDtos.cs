namespace SalesInventory.Application.Dtos;

public record SupplierDto(
    int Id, string Code, string Name, string? ContactPerson, string Phone,
    string? Email, string? Address, bool IsActive, DateTime CreatedAt);

// Validation rules live in Validators/SupplierValidators.cs (FluentValidation).
public record CreateSupplierDto(
    string Code, string Name, string? ContactPerson, string Phone, string? Email, string? Address);

public record UpdateSupplierDto(
    string Code, string Name, string? ContactPerson, string Phone, string? Email, string? Address, bool IsActive);
