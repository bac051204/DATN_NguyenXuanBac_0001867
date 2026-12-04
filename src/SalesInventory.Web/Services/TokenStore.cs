using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace SalesInventory.Web.Services;

/// <summary>
/// Holds the JWT for the current browser tab (circuit). Persisted in ProtectedSessionStorage
/// (encrypted with ASP.NET Data Protection) so a page refresh keeps the user logged in.
/// </summary>
public class TokenStore(ProtectedSessionStorage storage, ILogger<TokenStore> logger)
{
    private const string Key = "auth";
    private bool _loaded;

    public string? Token { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public string? Email { get; private set; }
    public IReadOnlyList<string> Roles { get; private set; } = [];

    public bool IsAuthenticated => Token is not null && ExpiresAt > DateTime.UtcNow;
    public bool IsInRole(string role) => Roles.Contains(role, StringComparer.Ordinal);

    /// <summary>Raised when the user logs in or out (e.g. after a 401), so the UI can react.</summary>
    public event Action? Changed;

    public async Task InitializeAsync()
    {
        if (_loaded) return;
        _loaded = true;
        try
        {
            var stored = await storage.GetAsync<StoredToken>(Key);
            if (stored is { Success: true, Value: { } value } && value.ExpiresAt > DateTime.UtcNow)
            {
                Apply(value.Token, value.ExpiresAt);
                // Menu and header were rendered before the token was read: let them refresh.
                Changed?.Invoke();
            }
        }
        catch (Exception ex)
        {
            // Corrupted or unreadable storage (e.g. keys rotated): start logged out.
            logger.LogWarning(ex, "Could not read the stored token.");
        }
    }

    public async Task SetAsync(string token, DateTime expiresAt)
    {
        Apply(token, expiresAt);
        await storage.SetAsync(Key, new StoredToken(token, expiresAt));
        Changed?.Invoke();
    }

    public async Task ClearAsync()
    {
        Token = null;
        Email = null;
        Roles = [];
        try { await storage.DeleteAsync(Key); }
        catch (Exception ex) { logger.LogDebug(ex, "Could not delete the stored token."); }
        Changed?.Invoke();
    }

    private void Apply(string token, DateTime expiresAt)
    {
        Token = token;
        ExpiresAt = expiresAt;
        (Email, Roles) = ReadClaims(token);
    }

    // Reads (does not validate) the JWT payload only to show the email and hide menu items;
    // the API still validates the token and enforces every permission.
    private static (string? Email, IReadOnlyList<string> Roles) ReadClaims(string token)
    {
        try
        {
            var payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            using var doc = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
            var root = doc.RootElement;
            var email = root.TryGetProperty("email", out var e) ? e.GetString() : null;
            var roles = !root.TryGetProperty("role", out var r) ? new List<string>()
                : r.ValueKind == JsonValueKind.Array ? r.EnumerateArray().Select(x => x.GetString()!).ToList()
                : [r.GetString()!];
            return (email, roles);
        }
        catch
        {
            return (null, []);
        }
    }

    private record StoredToken(string Token, DateTime ExpiresAt);
}
