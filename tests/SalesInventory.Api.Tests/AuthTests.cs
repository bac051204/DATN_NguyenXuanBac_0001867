using System.Net;
using System.Net.Http.Json;
using SalesInventory.Application.Dtos;
using SalesInventory.Domain;

namespace SalesInventory.Api.Tests;

public class AuthTests : IDisposable
{
    private readonly TestApi _api = new();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task RegisterThenLogin_ReturnsJwtWithThreeParts()
    {
        var client = _api.Anonymous();

        var register = await client.PostAsJsonAsync("/api/auth/register", new RegisterDto("new@test.local", "Abcdef12", "Nguyễn Văn A"));
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);

        var login = await client.PostAsJsonAsync("/api/auth/login", new LoginDto("new@test.local", "Abcdef12"));
        var result = await login.Content.ReadFromJsonAsync<LoginResultDto>(TestApi.Json);
        Assert.Equal(3, result!.Token.Split('.').Length);
        Assert.True(result.ExpiresAt > DateTime.UtcNow.AddMinutes(55));
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409()
    {
        var client = _api.Anonymous();
        await client.PostAsJsonAsync("/api/auth/register", new RegisterDto("dup@test.local", "Abcdef12", "A"));

        var again = await client.PostAsJsonAsync("/api/auth/register", new RegisterDto("dup@test.local", "Abcdef12", "B"));

        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    [Fact]
    public async Task Register_WeakPassword_Returns400()
    {
        var response = await _api.Anonymous().PostAsJsonAsync("/api/auth/register", new RegisterDto("weak@test.local", "abcdefgh", "A"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var response = await _api.Anonymous().PostAsJsonAsync("/api/auth/login", new LoginDto(TestApi.AdminEmail, "Wrong12345"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_FiveFailures_LocksAccount()
    {
        var client = _api.Anonymous();
        await client.PostAsJsonAsync("/api/auth/register", new RegisterDto("lock@test.local", "Abcdef12", "A"));
        for (var i = 0; i < 5; i++)
            await client.PostAsJsonAsync("/api/auth/login", new LoginDto("lock@test.local", "Wrong12345"));

        // Even the right password is refused while locked.
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto("lock@test.local", "Abcdef12"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("tạm khóa", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_Returns401()
    {
        var response = await _api.Anonymous().GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(AppRoles.SalesStaff)]
    [InlineData(AppRoles.WarehouseManager)]
    public async Task NonAdmin_CanReadProducts_ButNotCreate(string role)
    {
        var client = await _api.AsRoleAsync(role);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/products")).StatusCode);
        var create = await client.PostAsJsonAsync("/api/products", new CreateProductDto("X-1", "Xyz", 0, 1, 1, 1));
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
    }

    [Fact]
    public async Task StockAdjust_OnlyAdmin()
    {
        var productId = await CreateProductAsync();
        var warehouse = await _api.AsRoleAsync(AppRoles.WarehouseManager);
        var admin = await _api.AsAdminAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.PostAsJsonAsync($"/api/products/{productId}/stock", new AdjustStockDto(1, "Kiểm kê"))).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync($"/api/products/{productId}/stock", new AdjustStockDto(1, "Kiểm kê"))).StatusCode);
    }

    [Fact]
    public async Task Orders_WarehouseManager403()
    {
        var warehouse = await _api.AsRoleAsync(AppRoles.WarehouseManager);

        Assert.Equal(HttpStatusCode.Forbidden, (await warehouse.GetAsync("/api/sales-orders")).StatusCode);
    }

    [Fact]
    public async Task AdminUsers_SalesStaff403_Admin200()
    {
        var sales = await _api.AsRoleAsync(AppRoles.SalesStaff);
        var admin = await _api.AsAdminAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await sales.GetAsync("/api/admin/users")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _api.Anonymous().GetAsync("/api/admin/users")).StatusCode);
        var users = await admin.GetFromJsonAsync<List<UserDto>>("/api/admin/users", TestApi.Json);
        Assert.Contains(users!, u => u.Email == TestApi.AdminEmail && u.Roles.Contains(AppRoles.Admin));
        Assert.DoesNotContain("PasswordHash", await admin.GetStringAsync("/api/admin/users"), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateUser_InvalidRole400_DuplicateEmail409()
    {
        var admin = await _api.AsAdminAsync();

        var badRole = await admin.PostAsJsonAsync("/api/admin/users", new CreateUserDto("a@test.local", "A", "Passw0rd1", "Kho"));
        Assert.Equal(HttpStatusCode.BadRequest, badRole.StatusCode);

        var dup = await admin.PostAsJsonAsync("/api/admin/users", new CreateUserDto(TestApi.AdminEmail, "A", "Passw0rd1", AppRoles.SalesStaff));
        Assert.Equal(HttpStatusCode.Conflict, dup.StatusCode);
    }

    [Fact]
    public async Task LockedUser_ExistingTokenRejected_UnlockRestoresAccess()
    {
        var admin = await _api.AsAdminAsync();
        var created = await admin.PostAsJsonAsync("/api/admin/users",
            new CreateUserDto("staff@test.local", "Staff", "Passw0rd1", AppRoles.SalesStaff));
        var user = (await created.Content.ReadFromJsonAsync<UserDto>(TestApi.Json))!;
        var staff = await _api.LoginAsync("staff@test.local", "Passw0rd1");

        await admin.PostAsync($"/api/admin/users/{user.Id}/lock", null);
        Assert.Equal(HttpStatusCode.Unauthorized, (await staff.GetAsync("/api/products")).StatusCode);

        await admin.PostAsync($"/api/admin/users/{user.Id}/unlock", null);
        Assert.Equal(HttpStatusCode.OK, (await staff.GetAsync("/api/products")).StatusCode);
    }

    [Fact]
    public async Task SetRolesAndResetPassword_Work()
    {
        var admin = await _api.AsAdminAsync();
        var created = await admin.PostAsJsonAsync("/api/admin/users",
            new CreateUserDto("emp@test.local", "Emp", "Passw0rd1", AppRoles.SalesStaff));
        var user = (await created.Content.ReadFromJsonAsync<UserDto>(TestApi.Json))!;

        var roles = await admin.PutAsJsonAsync($"/api/admin/users/{user.Id}/roles", new SetRolesDto([AppRoles.WarehouseManager]));
        Assert.Equal(HttpStatusCode.NoContent, roles.StatusCode);
        var reset = await admin.PostAsJsonAsync($"/api/admin/users/{user.Id}/reset-password", new ResetPasswordDto("NewPassw0rd"));
        Assert.Equal(HttpStatusCode.NoContent, reset.StatusCode);

        var emp = await _api.LoginAsync("emp@test.local", "NewPassw0rd");
        Assert.Equal(HttpStatusCode.OK, (await emp.GetAsync("/api/purchase-orders")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.PostAsync("/api/admin/users/missing/unlock", null)).StatusCode);
    }

    private async Task<int> CreateProductAsync()
    {
        var admin = await _api.AsAdminAsync();
        var response = await admin.PostAsJsonAsync("/api/products", new CreateProductDto("SP-AUTH", "Bút", 0, 1000, 5, 1));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProductDto>(TestApi.Json))!.Id;
    }

    [Fact]
    public async Task SelfRegisteredUserWithoutRole_Gets403OnBusinessAndAssistantEndpoints()
    {
        var client = _api.Anonymous();
        await client.PostAsJsonAsync("/api/auth/register", new RegisterDto("norole@test.local", "Abcdef12", "Không vai trò"));
        var user = await _api.LoginAsync("norole@test.local", "Abcdef12");

        Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync("/api/products")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.GetAsync("/api/categories")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await user.PostAsJsonAsync("/api/assistant/ask", new { question = "hi" })).StatusCode);
    }

    [Fact]
    public async Task Responses_CarrySecurityHeaders()
    {
        var response = await _api.Anonymous().GetAsync("/api/health");

        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
    }
}

public class AuthRateLimitTests
{
    [Fact]
    public async Task Login_TooManyRequestsFromSameClient_Returns429()
    {
        using var api = new TestApi(settings: new Dictionary<string, string?> { ["RateLimiting:AuthPermitLimit"] = "3" });
        var client = api.Anonymous();

        var codes = new List<HttpStatusCode>();
        for (var i = 0; i < 4; i++)
            codes.Add((await client.PostAsJsonAsync("/api/auth/login", new LoginDto("x@test.local", "Wrong12345"))).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, codes[^1]);
    }
}
