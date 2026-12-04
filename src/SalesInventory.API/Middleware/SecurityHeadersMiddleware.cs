namespace SalesInventory.Api.Middleware;

/// <summary>Basic hardening headers on every response (security review S-05).</summary>
public class SecurityHeadersMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        var headers = context.Response.Headers;
        headers["X-Content-Type-Options"] = "nosniff";       // no MIME sniffing (e.g. uploaded files)
        headers["X-Frame-Options"] = "DENY";                 // no clickjacking via iframes
        headers["Referrer-Policy"] = "no-referrer";
        return next(context);
    }
}
