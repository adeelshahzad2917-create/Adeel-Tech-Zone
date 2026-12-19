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
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Product>().Property(x => x.Price).HasPrecision(12,2);
        builder.Entity<Product>().Property(x => x.CompareAtPrice).HasPrecision(12,2);
        builder.Entity<Order>().Property(x => x.Total).HasPrecision(12,2);
        builder.Entity<Order>().Property(x => x.Subtotal).HasPrecision(12,2);
        builder.Entity<Order>().Property(x => x.DeliveryFee).HasPrecision(12,2);
        builder.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(12,2);
        builder.Entity<OrderItem>().HasOne<Order>().WithMany(x => x.Items).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Product>().HasIndex(x => x.Name);
        builder.Entity<Order>().HasIndex(x => new { x.UserId, x.CreatedAtUtc });
    }
}