using Microsoft.AspNetCore.Identity;
using SalesInventory.Application.Common;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;

namespace SalesInventory.Infrastructure.Identity;

public class AuthService(UserManager<ApplicationUser> users, ITokenService tokens) : IAuthService
{
    // One generic message so callers cannot probe which emails exist.
    private const string InvalidCredentials = "Email hoặc mật khẩu không đúng.";

    public async Task RegisterAsync(RegisterDto dto)
    {
        var user = new ApplicationUser { UserName = dto.Email.Trim(), Email = dto.Email.Trim(), FullName = dto.FullName.Trim() };
        // Identity hashes the password; we never touch the hash ourselves.
        (await users.CreateAsync(user, dto.Password)).ThrowIfFailed();
    }

    public async Task<LoginResultDto> LoginAsync(LoginDto dto)
    {
        var user = await users.FindByEmailAsync(dto.Email.Trim())
                   ?? throw new UnauthorizedException(InvalidCredentials);

        if (await users.IsLockedOutAsync(user))
            throw new UnauthorizedException(LockedMessage(user));

        if (!await users.CheckPasswordAsync(user, dto.Password))
        {
            // Counts failed attempts; Identity locks the account after MaxFailedAccessAttempts (SRS FR-02).
            await users.AccessFailedAsync(user);
            if (await users.IsLockedOutAsync(user))
                throw new UnauthorizedException(LockedMessage(user));
            throw new UnauthorizedException(InvalidCredentials);
        }

        await users.ResetAccessFailedCountAsync(user);
        var roles = await users.GetRolesAsync(user);
        return tokens.CreateToken(user.Id, user.Email!, roles);
    }

    internal static string LockedMessage(ApplicationUser user) =>
        user.LockoutEnd is { } end && end < DateTimeOffset.MaxValue.AddYears(-1)
            ? $"Tài khoản tạm khóa đến {end.ToOffset(TimeSpan.FromHours(7)):HH:mm dd/MM/yyyy} (giờ Việt Nam)."
            : "Tài khoản đã bị vô hiệu hóa. Vui lòng liên hệ quản trị viên.";
}
