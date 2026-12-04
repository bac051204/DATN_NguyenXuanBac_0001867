using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalesInventory.Domain.Entities;
using SalesInventory.Infrastructure.Identity;

namespace SalesInventory.Infrastructure.Persistence;

// IdentityDbContext adds the AspNetUsers / AspNetRoles / ... tables to the same database.
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<KnowledgeChunk> KnowledgeChunks => Set<KnowledgeChunk>();
    public DbSet<ChatConversation> ChatConversations => Set<ChatConversation>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Must run first: configures the Identity tables.
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ApplicationUser>().Property(u => u.FullName).HasMaxLength(100);

        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.Property(c => c.Description).HasMaxLength(500);
            e.HasData(
                new Category { Id = 1, Name = "Văn phòng phẩm" },
                new Category { Id = 2, Name = "Đồ gia dụng" },
                new Category { Id = 3, Name = "Thực phẩm" });
        });

        modelBuilder.Entity<Supplier>(e =>
        {
            e.Property(s => s.Code).HasMaxLength(20).IsUnicode(false).IsRequired();
            e.HasIndex(s => s.Code).IsUnique();
            e.Property(s => s.Name).HasMaxLength(200).IsRequired();
            e.Property(s => s.ContactPerson).HasMaxLength(100);
            // varchar(15): digits only, validated in the service layer.
            e.Property(s => s.Phone).HasMaxLength(15).IsUnicode(false).IsRequired();
            e.Property(s => s.Email).HasMaxLength(254);
            e.Property(s => s.Address).HasMaxLength(500);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.Property(c => c.FullName).HasMaxLength(100).IsRequired();
            // varchar(15), unique: used to look up customers at checkout (FR-21).
            e.Property(c => c.Phone).HasMaxLength(15).IsUnicode(false).IsRequired();
            e.HasIndex(c => c.Phone).IsUnique();
            // Customer list is ordered by name (Bài 48).
            e.HasIndex(c => c.FullName);
            e.Property(c => c.Email).HasMaxLength(254);
            e.Property(c => c.Address).HasMaxLength(500);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Sku).HasMaxLength(50).IsRequired();
            e.HasIndex(p => p.Sku).IsUnique();
            // Default sort and search of the product list (Bài 48).
            e.HasIndex(p => p.Name);
            e.HasIndex(p => new { p.CategoryId, p.IsActive });
            e.Property(p => p.Name).HasMaxLength(200).IsRequired();
            e.Property(p => p.Description).HasMaxLength(2000);
            e.Property(p => p.Unit).HasMaxLength(20).IsRequired();
            e.Property(p => p.ImageUrl).HasMaxLength(500);
            e.Property(p => p.PurchasePrice).HasPrecision(18, 2);
            e.Property(p => p.SalePrice).HasPrecision(18, 2);
            e.Property(p => p.AverageCost).HasPrecision(18, 2);
            e.Property(p => p.ReorderLevel).HasDefaultValue(0);
            // Optimistic concurrency on stock (was [ConcurrencyCheck] on the entity).
            e.Property(p => p.StockQuantity).IsConcurrencyToken();
            e.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Products_PurchasePrice_NonNegative", "[PurchasePrice] >= 0");
                t.HasCheckConstraint("CK_Products_SalePrice_NonNegative", "[SalePrice] >= 0");
                t.HasCheckConstraint("CK_Products_StockQuantity_NonNegative", "[StockQuantity] >= 0");
                t.HasCheckConstraint("CK_Products_ReorderLevel_NonNegative", "[ReorderLevel] >= 0");
            });
        });

        modelBuilder.Entity<PurchaseOrder>(e =>
        {
            e.Property(p => p.Code).HasMaxLength(20).IsUnicode(false).IsRequired();
            e.HasIndex(p => p.Code).IsUnique();
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20).IsUnicode(false);
            e.Property(p => p.Note).HasMaxLength(500);
            e.Property(p => p.TotalAmount).HasPrecision(18, 2);
            e.Property(p => p.OrderDate).HasColumnType("date");
            e.HasIndex(p => new { p.SupplierId, p.OrderDate });
            e.HasIndex(p => new { p.Status, p.OrderDate });
            e.HasOne(p => p.Supplier).WithMany().HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);
            // Audit columns point to AspNetUsers; no navigation so Domain stays free of Identity types.
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(p => p.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(p => p.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(p => p.CancelledByUserId).OnDelete(DeleteBehavior.Restrict);
            // Document lines are owned by the document: cascade delete (database-design.md 1).
            e.HasMany(p => p.Items).WithOne(i => i.PurchaseOrder).HasForeignKey(i => i.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
            e.ToTable(t => t.HasCheckConstraint("CK_PurchaseOrders_TotalAmount_NonNegative", "[TotalAmount] >= 0"));
        });

        modelBuilder.Entity<PurchaseOrderItem>(e =>
        {
            e.HasIndex(i => new { i.PurchaseOrderId, i.ProductId }).IsUnique();
            e.Property(i => i.UnitCost).HasPrecision(18, 2);
            e.Property(i => i.LineTotal).HasPrecision(18, 2);
            e.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_PurchaseOrderItems_Quantity_Positive", "[Quantity] > 0");
                t.HasCheckConstraint("CK_PurchaseOrderItems_UnitCost_NonNegative", "[UnitCost] >= 0");
            });
        });

        modelBuilder.Entity<KnowledgeChunk>(e =>
        {
            e.Property(k => k.SourceTitle).HasMaxLength(200).IsRequired();
            e.Property(k => k.EmbeddingProvider).HasMaxLength(100).IsUnicode(false).IsRequired();
            e.HasIndex(k => new { k.EmbeddingProvider, k.SourceTitle });
        });

        // Table names follow docs/database-design.md 3.7.
        modelBuilder.Entity<ChatConversation>(e =>
        {
            e.ToTable("AiConversations");
            e.Property(c => c.Title).HasMaxLength(200).IsRequired();
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(c => new { c.UserId, c.UpdatedAt });
            e.HasMany(c => c.Messages).WithOne(m => m.Conversation).HasForeignKey(m => m.ConversationId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ChatMessage>(e =>
        {
            e.ToTable("AiMessages", t => t.HasCheckConstraint("CK_AiMessages_Role", "[Role] IN ('user','assistant')"));
            e.Property(m => m.Role).HasMaxLength(20).IsUnicode(false).IsRequired();
            e.Property(m => m.Content).IsRequired();
        });

        modelBuilder.Entity<StockMovement>(e =>
        {
            e.Property(m => m.MovementType).HasConversion<string>().HasMaxLength(20).IsUnicode(false);
            e.Property(m => m.ReferenceType).HasMaxLength(30).IsUnicode(false).IsRequired();
            e.Property(m => m.Reason).HasMaxLength(500);
            e.Property(m => m.UnitCost).HasPrecision(18, 2);
            e.Property(m => m.CreatedAtUtc).HasColumnType("datetime2(0)");
            e.HasOne(m => m.Product).WithMany().HasForeignKey(m => m.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(m => m.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            // ReferenceId is polymorphic (PurchaseOrder / SalesOrder / StockCount): no FK by design.
            e.HasIndex(m => new { m.ProductId, m.Id });
            e.HasIndex(m => new { m.ReferenceType, m.ReferenceId });
            e.HasIndex(m => m.CreatedAtUtc);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_StockMovements_Quantity_NonZero", "[Quantity] <> 0");
                t.HasCheckConstraint("CK_StockMovements_QuantityAfter_NonNegative", "[QuantityAfter] >= 0");
                t.HasCheckConstraint("CK_StockMovements_MovementType",
                    "[MovementType] IN ('Import','Sale','Adjustment')");
                t.HasCheckConstraint("CK_StockMovements_ReferenceType",
                    "[ReferenceType] IN ('PurchaseOrder','SalesOrder','StockCount')");
                t.HasCheckConstraint("CK_StockMovements_QuantitySign",
                    "([MovementType] = 'Import' AND [Quantity] > 0) OR ([MovementType] = 'Sale' AND [Quantity] < 0) OR [MovementType] = 'Adjustment'");
            });
        });

        modelBuilder.Entity<SalesOrder>(e =>
        {
            e.Property(o => o.Code).HasMaxLength(20).IsUnicode(false).IsRequired();
            e.HasIndex(o => o.Code).IsUnique();
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20).IsUnicode(false);
            e.Property(o => o.Note).HasMaxLength(500);
            e.Property(o => o.CancelReason).HasMaxLength(500);
            e.Property(o => o.Subtotal).HasPrecision(18, 2);
            e.Property(o => o.DiscountAmount).HasPrecision(18, 2);
            e.Property(o => o.TotalAmount).HasPrecision(18, 2);
            e.HasIndex(o => new { o.CreatedByUserId, o.OrderDate });
            e.HasIndex(o => new { o.Status, o.CompletedAt });
            e.HasMany(o => o.Items).WithOne(i => i.SalesOrder).HasForeignKey(i => i.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
            // Optional FK: null means walk-in customer.
            e.HasOne(o => o.Customer).WithMany(c => c.SalesOrders).HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(o => o.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<ApplicationUser>().WithMany().HasForeignKey(o => o.CancelledByUserId).OnDelete(DeleteBehavior.Restrict);
            // Cross-column money checks only on SQL Server: SQLite (tests) stores decimal as TEXT and would
            // compare the values as strings.
            if (Database.IsSqlServer())
            {
                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_SalesOrders_Money_NonNegative",
                        "[Subtotal] >= 0 AND [DiscountAmount] >= 0 AND [TotalAmount] >= 0 AND [DiscountAmount] <= [Subtotal]");
                    t.HasCheckConstraint("CK_SalesOrders_Total", "[TotalAmount] = [Subtotal] - [DiscountAmount]");
                });
            }
        });

        modelBuilder.Entity<SalesOrderItem>(e =>
        {
            e.HasIndex(i => new { i.SalesOrderId, i.ProductId }).IsUnique();
            e.Property(i => i.ProductName).HasMaxLength(200).IsRequired();
            e.Property(i => i.UnitPrice).HasPrecision(18, 2);
            e.Property(i => i.LineTotal).HasPrecision(18, 2);
            e.Property(i => i.UnitCost).HasPrecision(18, 2);
            // A product that has been sold cannot be deleted.
            e.HasOne(i => i.Product).WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t => t.HasCheckConstraint("CK_SalesOrderItems_Quantity", "[Quantity] BETWEEN 1 AND 9999"));
        });
    }
}
