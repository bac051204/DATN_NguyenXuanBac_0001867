using System.ComponentModel.DataAnnotations;

namespace SalesInventory.Application.Dtos;

public record RegisterDto(
    [Required, EmailAddress, MaxLength(254)] string Email,
    [Required, MinLength(8), MaxLength(100)] string Password,
    [Required, MaxLength(100)] string FullName);

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);

/// <summary>JWT returned after a successful login; ExpiresAt is UTC.</summary>
public record LoginResultDto(string Token, DateTime ExpiresAt);

/// <summary>Account as shown to Admin. Never contains the password hash or security stamps.</summary>
public record UserDto(string Id, string Email, string FullName, IReadOnlyList<string> Roles, bool IsLocked, DateTimeOffset? LockoutEnd);

public record CreateUserDto(
    [Required, EmailAddress, MaxLength(254)] string Email,
    [Required, MaxLength(100)] string FullName,
    [Required, MinLength(8), MaxLength(100)] string TemporaryPassword,
    [Required] string Role);

/// <summary>SRS FR-03: every account holds exactly one role.</summary>
public record SetRolesDto([Required, MinLength(1), MaxLength(1)] List<string> Roles);

public record ResetPasswordDto([Required, MinLength(8), MaxLength(100)] string NewPassword);
