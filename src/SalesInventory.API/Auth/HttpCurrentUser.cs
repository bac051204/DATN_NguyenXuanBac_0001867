using System.Security.Claims;
using SalesInventory.Application.Common;

namespace SalesInventory.Api.Auth;

/// <summary>Reads the user id ("sub" mapped to NameIdentifier) from the current HTTP request.</summary>
public class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? UserId => accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}
