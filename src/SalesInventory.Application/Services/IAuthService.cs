using SalesInventory.Application.Dtos;

namespace SalesInventory.Application.Services;

public interface IAuthService
{
    /// <summary>Self-registration; the new account has no role until an Admin assigns one.</summary>
    Task RegisterAsync(RegisterDto dto);
    Task<LoginResultDto> LoginAsync(LoginDto dto);
}

/// <summary>Issues signed access tokens. Implemented in the API project, where the JWT libraries live.</summary>
public interface ITokenService
{
    LoginResultDto CreateToken(string userId, string email, IEnumerable<string> roles);
}

/// <summary>Admin-only account management (UC-02).</summary>
public interface IUserAdminService
{
    Task<List<UserDto>> GetUsersAsync();
    Task<UserDto> CreateUserAsync(CreateUserDto dto);
    Task SetRolesAsync(string id, SetRolesDto dto, string currentUserId);
    Task LockAsync(string id, string currentUserId);
    Task UnlockAsync(string id);
    Task ResetPasswordAsync(string id, ResetPasswordDto dto);
}
