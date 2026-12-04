using Microsoft.AspNetCore.Identity;
using SalesInventory.Application.Common;

namespace SalesInventory.Infrastructure.Identity;

internal static class IdentityResultExtensions
{
    /// <summary>Duplicate email/user name is a business conflict (409); any other Identity error is bad input (400).</summary>
    public static void ThrowIfFailed(this IdentityResult result)
    {
        if (result.Succeeded) return;
        var message = string.Join(" ", result.Errors.Select(e => e.Description));
        if (result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName"))
            throw new BusinessRuleException(message);
        throw new InvalidInputException(message);
    }
}
