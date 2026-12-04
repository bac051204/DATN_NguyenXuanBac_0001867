using System.ComponentModel.DataAnnotations;

namespace SalesInventory.Application.Dtos;

/// <summary>Category as returned by the API.</summary>
public record CategoryDto(int Id, string Name, string? Description);

public record CreateCategoryDto(
    [Required, MaxLength(100)] string Name,
    [MaxLength(500)] string? Description);

public record UpdateCategoryDto(
    [Required, MaxLength(100)] string Name,
    [MaxLength(500)] string? Description);
