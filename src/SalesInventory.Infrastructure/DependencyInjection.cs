using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalesInventory.Application.Repositories;
using SalesInventory.Application.Services;
using SalesInventory.Infrastructure.Identity;
using SalesInventory.Infrastructure.Persistence;
using SalesInventory.Infrastructure.Repositories;

namespace SalesInventory.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // The connection string is NOT stored in appsettings.json. In Development it comes from user-secrets:
        //   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<connection string>" --project src\SalesInventory.API
        // In deployed environments it comes from the ConnectionStrings__DefaultConnection environment variable.
        services.AddDbContext<AppDbContext>(o =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "ConnectionStrings:DefaultConnection is not configured. Run: " +
                    "dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<connection string>\" " +
                    "--project src\\SalesInventory.API (or set the ConnectionStrings__DefaultConnection environment variable).");
            }
            o.UseSqlServer(connectionString);
        });

        // Generic repository: one EF Core implementation for every entity type.
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
        services.AddScoped<ISalesOrderRepository, SalesOrderRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IReportRepository, ReportRepository>();

        // Sales assistant (Week 9). The API key is read from configuration (user-secrets / environment),
        // never from appsettings.json, and only ever placed in the outgoing request header.
        var assistant = configuration.GetSection("Anthropic").Get<SalesInventory.Application.Assistant.AssistantOptions>()
                        ?? new SalesInventory.Application.Assistant.AssistantOptions();
        assistant.ApiKey ??= configuration["ANTHROPIC_API_KEY"];
        services.AddSingleton(assistant);
        services.AddHttpClient(SalesInventory.Infrastructure.Assistant.AnthropicChatService.HttpClientName, c =>
        {
            c.BaseAddress = new Uri(assistant.BaseUrl);
            c.Timeout = TimeSpan.FromSeconds(assistant.TimeoutSeconds);
        });
        services.AddScoped<SalesInventory.Application.Assistant.ILlmClient, SalesInventory.Infrastructure.Assistant.AnthropicChatService>();

        var embeddings = configuration.GetSection("Embeddings").Get<SalesInventory.Application.Assistant.EmbeddingOptions>()
                         ?? new SalesInventory.Application.Assistant.EmbeddingOptions();
        services.AddSingleton(embeddings);
        if (string.Equals(embeddings.Provider, "voyage", StringComparison.OrdinalIgnoreCase))
        {
            services.AddHttpClient(SalesInventory.Infrastructure.Assistant.VoyageEmbeddingService.HttpClientName,
                c => c.BaseAddress = new Uri("https://api.voyageai.com/"));
            services.AddScoped<SalesInventory.Application.Assistant.IEmbeddingService, SalesInventory.Infrastructure.Assistant.VoyageEmbeddingService>();
        }
        else
        {
            services.AddSingleton<SalesInventory.Application.Assistant.IEmbeddingService, SalesInventory.Application.Assistant.LocalHashEmbeddingService>();
        }
        services.AddSingleton<IInvoicePdfGenerator, SalesInventory.Infrastructure.Documents.InvoicePdfGenerator>();
        services.AddSingleton<IRevenueExcelExporter, SalesInventory.Infrastructure.Documents.RevenueExcelExporter>();
        // QuestPDF Community license (free for individuals / small organisations).
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        services.AddScoped<SalesInventory.Application.Common.IUnitOfWork, UnitOfWork>();

        // ASP.NET Core Identity (users/roles stored by EF Core). Password policy follows SRS FR-05,
        // lockout follows FR-02 (5 failed logins -> locked 15 minutes).
        services.AddIdentityCore<ApplicationUser>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 8;
                o.Password.RequireUppercase = true;
                o.Password.RequireLowercase = true;
                o.Password.RequireDigit = true;
                o.Password.RequireNonAlphanumeric = false;
                o.Lockout.AllowedForNewUsers = true;
                o.Lockout.MaxFailedAccessAttempts = 5;
                o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddErrorDescriber<VietnameseIdentityErrorDescriber>()
            .AddDefaultTokenProviders();
        services.AddDataProtection();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserAdminService, UserAdminService>();

        return services;
    }
}
