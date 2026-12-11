using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);
        
         
    modelBuilder.Entity<Product>()
    .HasOne(p => p.Brand)
    .WithMany(b => b.Products)
    .HasForeignKey(p => p.BrandId)
    .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
    modelBuilder.Entity<Cart>().HasIndex(c => c.UserId).IsUnique();
    modelBuilder.Entity<Cart>().HasOne(c => c.User).WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
    modelBuilder.Entity<CartItem>().HasIndex(i => new { i.CartId, i.ProductId }).IsUnique();
    modelBuilder.Entity<Inventory>()
        .HasOne(i => i.Product)
        .WithOne(p => p.Inventory)
        .HasForeignKey<Inventory>(i => i.ProductId)
        .OnDelete(DeleteBehavior.Cascade);
    modelBuilder.Entity<Inventory>().HasIndex(i => i.ProductId).IsUnique();
    modelBuilder.Entity<Inventory>().Property(i => i.AvailableStock).HasDefaultValue(0);
    modelBuilder.Entity<Inventory>().Property(i => i.ReorderLevel).HasDefaultValue(0);
    modelBuilder.Entity<Inventory>().ToTable(t => t.HasCheckConstraint("CK_Inventories_AvailableStock_NonNegative", "[AvailableStock] >= 0"));
    modelBuilder.Entity<Inventory>().ToTable(t => t.HasCheckConstraint("CK_Inventories_ReorderLevel_NonNegative", "[ReorderLevel] >= 0"));
    modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
    modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
    modelBuilder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);
    modelBuilder.Entity<Order>().HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
    modelBuilder.Entity<Order>().HasMany(o => o.Items).WithOne(i => i.Order).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
    modelBuilder.Entity<Order>().HasOne(o => o.Payment).WithOne(p => p.Order).HasForeignKey<Payment>(p => p.OrderId).OnDelete(DeleteBehavior.Cascade);
}
}