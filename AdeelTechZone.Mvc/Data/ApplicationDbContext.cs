using AdeelTechZone.Mvc.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AdeelTechZone.Mvc.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();
    public DbSet<Review> Reviews => Set<Review>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Product>().Property(x => x.Price).HasPrecision(12,2);
        builder.Entity<Product>().Property(x => x.CompareAtPrice).HasPrecision(12,2);
        builder.Entity<Order>().Property(x => x.Total).HasPrecision(12,2);
        builder.Entity<Order>().Property(x => x.Subtotal).HasPrecision(12,2);
        builder.Entity<Order>().Property(x => x.DeliveryFee).HasPrecision(12,2);
        builder.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(12,2);
        builder.Entity<OrderItem>().HasOne(x => x.Order).WithMany(x => x.Items).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Product>().HasIndex(x => x.Name);
        builder.Entity<Order>().HasIndex(x => new { x.UserId, x.CreatedAtUtc });
        builder.Entity<Review>().HasIndex(x => new { x.ProductId, x.UserId }).IsUnique();
        builder.Entity<Review>().HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<CustomerAddress>().HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}