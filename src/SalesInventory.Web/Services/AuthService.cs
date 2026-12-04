using SalesInventory.Web.Models;

namespace SalesInventory.Web.Services;

/// <summary>Login / logout against POST /api/auth/login; the token is kept in <see cref="TokenStore"/>.</summary>
public class AuthService(IApiClient api, TokenStore tokens)
{
    /// <returns>null on success, otherwise a user-facing error message.</returns>
    public async Task<string?> LoginAsync(string email, string password)
    {
        try
        {
            var result = await api.PostAsync<LoginResult>("api/auth/login", new { email, password });
            await tokens.SetAsync(result.Token, result.ExpiresAt);
            return null;
        }
        catch (ApiException ex) when (ex.StatusCode == 401)
        {
            // Generic message or the lockout message ("Tài khoản tạm khóa đến ...") from the API.
            return ex.Message.Contains("khóa") ? ex.Message : "Sai tên đăng nhập hoặc mật khẩu.";
        }
        catch (ApiException ex)
        {
            return string.Join(" ", ex.AllMessages);
        }
    }

    public Task LogoutAsync() => tokens.ClearAsync();
}
