using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace SalesInventory.Api.Auth;

/// <summary>Rate limits (Bài 54). Numbers come from configuration section "RateLimiting".</summary>
public static class RateLimitPolicies
{
    public const string Chat = "chat";
    public const string Auth = "auth";

    public static IServiceCollection AddAppRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        var permitLimit = configuration.GetValue("RateLimiting:ChatPermitLimit", 10);
        var window = TimeSpan.FromSeconds(configuration.GetValue("RateLimiting:ChatWindowSeconds", 60));

        var authLimit = configuration.GetValue("RateLimiting:AuthPermitLimit", 20);
        var authWindow = TimeSpan.FromSeconds(configuration.GetValue("RateLimiting:AuthWindowSeconds", 60));

        return services.AddRateLimiter(o =>
        {
            // Login/register: per client IP (no user yet). Complements the per-account lockout (FR-02)
            // against password spraying across many accounts (security review S-02).
            o.AddPolicy(Auth, http =>
                RateLimitPartition.GetFixedWindowLimiter(
                    http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = authLimit, Window = authWindow, QueueLimit = 0 }));

            // Partition by user id, so one user cannot use up another user's quota.
            o.AddPolicy(Chat, http =>
                RateLimitPartition.GetFixedWindowLimiter(
                    http.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? http.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = permitLimit, Window = window, QueueLimit = 0 }));

            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.OnRejected = async (context, ct) =>
            {
                var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var wait) ? wait : window;
                context.HttpContext.Response.Headers.RetryAfter =
                    ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails
                {
                    Status = StatusCodes.Status429TooManyRequests,
                    Title = $"Bạn gửi quá nhiều câu hỏi. Vui lòng thử lại sau {(int)Math.Ceiling(retryAfter.TotalSeconds)} giây."
                }, (System.Text.Json.JsonSerializerOptions?)null, "application/problem+json", ct);
            };
        });
    }
}
