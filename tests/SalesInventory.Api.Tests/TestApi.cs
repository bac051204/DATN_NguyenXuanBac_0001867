using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SalesInventory.Application.Dtos;
using SalesInventory.Infrastructure.Persistence;

namespace SalesInventory.Api.Tests;

/// <summary>
/// In-process API over its own SQLite in-memory database, with test-only JWT key and bootstrap Admin.
/// </summary>
public sealed class TestApi : IDisposable
{
    public const string AdminEmail = "admin@test.local";
    public const string AdminPassword = "Admin12345";

    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly TestDb _db = new();
    private readonly WebApplicationFactory<Program> _factory;

    /// <summary>Isolated web root so uploads never land in the real project folder.</summary>
    public string WebRoot { get; } = Directory.CreateTempSubdirectory("si-webroot-").FullName;

    /// <param name="configureServices">Extra service overrides (e.g. a fake LLM client).</param>
    /// <param name="settings">Extra configuration values.</param>
    public TestApi(Action<IServiceCollection>? configureServices = null, IDictionary<string, string?>? settings = null)
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            // Tests log in many times from the same (empty) IP; individual tests lower this when needed.
            builder.UseSetting("RateLimiting:AuthPermitLimit", "10000");
            foreach (var (key, value) in settings ?? new Dictionary<string, string?>())
                builder.UseSetting(key, value);
            // Test-only values; real ones live in user-secrets / environment variables.
            builder.UseSetting("Jwt:Key", "test-signing-key-at-least-32-bytes-long!!");
            builder.UseSetting("SeedAdmin:Email", AdminEmail);
            builder.UseSetting("SeedAdmin:Password", AdminPassword);
            builder.UseSetting(Microsoft.AspNetCore.Hosting.WebHostDefaults.WebRootKey, WebRoot);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<AppDbContext>>();
                services.AddDbContext<AppDbContext>(o => o.UseSqlite(_db.Connection));
                configureServices?.Invoke(services);
            });
        });
    }

    public TestDb Db => _db;

    /// <summary>Client without a token.</summary>
    public HttpClient Anonymous() => _factory.CreateClient();

    public async Task<HttpClient> AsAdminAsync() => await LoginAsync(AdminEmail, AdminPassword);

    /// <summary>Creates an employee through the admin API, then returns a client logged in as that employee.</summary>
    public async Task<HttpClient> AsRoleAsync(string role)
    {
        var admin = await AsAdminAsync();
        var email = $"{role.ToLowerInvariant()}-{Guid.NewGuid():N}@test.local";
        var created = await admin.PostAsJsonAsync("/api/admin/users", new CreateUserDto(email, role, "Passw0rd1", role));
        created.EnsureSuccessStatusCode();
        return await LoginAsync(email, "Passw0rd1");
    }

    public async Task<HttpClient> LoginAsync(string email, string password)
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginDto(email, password));
        response.EnsureSuccessStatusCode();
        var login = (await response.Content.ReadFromJsonAsync<LoginResultDto>(Json))!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
        return client;
    }

    public void Dispose()
    {
        _factory.Dispose();
        _db.Dispose();
        try { Directory.Delete(WebRoot, recursive: true); } catch (IOException) { }
    }
}
