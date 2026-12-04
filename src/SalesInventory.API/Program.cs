using Serilog;
using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SalesInventory.Api.Auth;
using SalesInventory.Api.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using SalesInventory.Application.Mappings;
using SalesInventory.Application.Services;
using SalesInventory.Infrastructure;
using SalesInventory.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

// Structured logging with Serilog: sinks and levels come from the "Serilog" section of appsettings.json
// (console + daily rolling file under logs/). Never log request bodies, passwords, tokens or keys.
builder.Services.AddSerilog((services, lc) => lc
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    // Show the /// <summary> of each action in Swagger UI.
    var xmlFile = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml");
    if (File.Exists(xmlFile)) o.IncludeXmlComments(xmlFile);

    // "Authorize" button: paste the JWT from POST /api/auth/login (without the "Bearer " prefix).
    var bearer = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "JWT từ POST /api/auth/login",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    o.AddSecurityDefinition("Bearer", bearer);
    o.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearer] = Array.Empty<string>() });
});
builder.Services.AddProblemDetails();

// DbContext + SQL Server; connection string comes from user-secrets / environment (see DependencyInjection.cs).
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);

// JWT: Issuer/Audience/ExpiresMinutes from appsettings.json, Jwt:Key from user-secrets / environment only.
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
builder.Services.AddSingleton(jwt);
builder.Services.AddSingleton<SalesInventory.Application.Services.ITokenService, JwtTokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwt.GetSigningKey(),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
        o.Events = new JwtBearerEvents
        {
            // SRS FR-03: a disabled (locked) or deleted account is rejected on its next request,
            // even if its token has not expired yet.
            OnTokenValidated = async ctx =>
            {
                var userId = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var users = ctx.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
                var user = userId is null ? null : await users.FindByIdAsync(userId);
                if (user is null || await users.IsLockedOutAsync(user))
                    ctx.Fail("Account is disabled.");
            }
        };
    });
builder.Services.AddAuthorization(AuthPolicies.Configure);
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
builder.Services.AddScoped<ISalesOrderService, SalesOrderService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IProductImageService, ProductImageService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();

// Sales assistant (Week 9): orchestration lives in Application; the LLM/embedding clients in Infrastructure.
builder.Services.AddScoped<SalesInventory.Application.Assistant.AssistantToolExecutor>();
builder.Services.AddScoped<SalesInventory.Application.Assistant.RagRetriever>();
builder.Services.AddScoped<SalesInventory.Application.Assistant.DocumentIngestionService>();
builder.Services.AddScoped<SalesInventory.Application.Assistant.IChatService, SalesInventory.Application.Assistant.SalesAssistantService>();
builder.Services.AddAppRateLimiting(builder.Configuration);

// CORS: closed by default. The Blazor Server app calls the API from the server, so browsers need no CORS;
// list explicit origins in Cors:AllowedOrigins only if a browser client is added. Never AllowAnyOrigin.
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddHsts(o => o.MaxAge = TimeSpan.FromDays(180));
builder.Services.AddSingleton(builder.Configuration.GetSection("Store").Get<StoreSettings>() ?? new StoreSettings());
builder.Services.AddScoped<IFileStorage, SalesInventory.Api.Services.LocalFileStorage>();
builder.Services.AddScoped<IStockLedger, StockLedger>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SalesInventory.Application.Common.ICurrentUser, HttpCurrentUser>();

// AutoMapper profiles and FluentValidation validators live in the Application assembly.
// AutoMapper 15+ (first version without the known DoS advisories) accepts an optional license key;
// without one it only logs a warning. Put it in user-secrets as AutoMapper:LicenseKey if you have one.
builder.Services.AddAutoMapper(cfg => cfg.LicenseKey = builder.Configuration["AutoMapper:LicenseKey"],
    typeof(AutoMapperProfile).Assembly);
builder.Services.AddValidatorsFromAssembly(typeof(AutoMapperProfile).Assembly);
// Runs validators automatically during model binding: invalid input -> 400 ValidationProblemDetails.
builder.Services.AddFluentValidationAutoValidation();

var app = builder.Build();

// Containers (Bài 57-58): apply pending EF Core migrations at startup when Database:MigrateOnStartup=true.
// Off by default so developers keep running "dotnet ef database update" themselves.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SalesInventory.Infrastructure.Persistence.AppDbContext>();
    app.Logger.LogInformation("Applying database migrations...");
    await Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.MigrateAsync(db.Database);
}

// Seed the 3 roles (+ bootstrap Admin if configured). A database outage must not stop the API
// from starting, so /api/health keeps answering.
try
{
    await app.Services.SeedIdentityAsync(app.Configuration);
}
catch (Exception ex)
{
    app.Logger.LogError(ex, "Identity seeding failed; roles may be missing until the next start.");
}

// Outermost: logs the FINAL status code (after the exception middleware turned errors into ProblemDetails).
// One structured line per request: method, path (no query string), status code, elapsed ms, user id.
app.UseSerilogRequestLogging(o =>
{
    o.EnrichDiagnosticContext = (diagnostics, http) =>
        diagnostics.Set("UserId", http.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous");
});


// First after request logging, so it catches exceptions from everything after it (auth, controllers, ...).
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();


// Production only: browsers must use HTTPS for this host (development keeps plain http profile working).
if (!app.Environment.IsDevelopment())
    app.UseHsts();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// Serves wwwroot, including uploaded product images under /uploads/products.
app.UseStaticFiles();
// Authentication must run before authorization.
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
// After authentication so the chat limiter can partition by user id.
app.UseRateLimiter();
app.MapControllers();

app.Run();

// Cho phép WebApplicationFactory<Program> trong project test truy cập.
public partial class Program;
