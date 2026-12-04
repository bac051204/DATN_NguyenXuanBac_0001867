using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalesInventory.Application.Dtos;
using SalesInventory.Application.Services;

namespace SalesInventory.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[Microsoft.AspNetCore.RateLimiting.EnableRateLimiting(SalesInventory.Api.Auth.RateLimitPolicies.Auth)]
public class AuthController(IAuthService auth) : ControllerBase
{
    /// <summary>Self-registration. The account has no role until an Admin assigns one (400 weak password, 409 duplicate email).</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        await auth.RegisterAsync(dto);
        return Ok(new { message = "Đăng ký thành công" });
    }

    /// <summary>Returns a JWT valid for 60 minutes; 401 with a generic message on wrong email/password.</summary>
    [HttpPost("login")]
    public Task<LoginResultDto> Login(LoginDto dto) => auth.LoginAsync(dto);
}
