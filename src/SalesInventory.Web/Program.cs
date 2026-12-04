using ApexCharts;
using SalesInventory.Web.Components;
using SalesInventory.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// One named HttpClient "ApiClient" for the whole app (project contract). BaseAddress comes from
// configuration (ApiBaseUrl), never hard-coded; AuthMessageHandler attaches the Bearer token.
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl is not configured (appsettings.json).");
builder.Services.AddCircuitServicesAccessor();
builder.Services.AddTransient<AuthMessageHandler>();
builder.Services.AddHttpClient(ApiClient.Name, c =>
    {
        c.BaseAddress = new Uri(apiBaseUrl);
        c.Timeout = TimeSpan.FromSeconds(30);
    })
    .AddHttpMessageHandler<AuthMessageHandler>();

// Typed client: pages only @inject IApiClient, never create HttpClient themselves.
builder.Services.AddScoped<IApiClient, ApiClient>();
builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddApexCharts();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
