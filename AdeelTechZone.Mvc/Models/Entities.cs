using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace AdeelTechZone.Mvc.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(80)] public string? FullName { get; set; }
    [StringLength(250)] public string? ShippingAddress { get; set; }
}
public class Category
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
public class Product
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(2000)] public string Description { get; set; } = "";
    [Range(0, 10000000)] public decimal Price { get; set; }
    [Range(0, 10000000)] public decimal? CompareAtPrice { get; set; }
    [Range(0, 100000)] public int Stock { get; set; }
    [StringLength(500)] public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
public enum OrderStatus { Pending, Confirmed, Processing, Shipped, Delivered, Cancelled }
public class Order
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required, StringLength(120)] public string CustomerName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, StringLength(30)] public string Phone { get; set; } = "";
    [Required, StringLength(300)] public string ShippingAddress { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }
    public string PaymentMethod { get; set; } = "Cash on Delivery";
    [StringLength(30)] public string PaymentStatus { get; set; } = "Unpaid";
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
public class CustomerAddress
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required, StringLength(80)] public string Label { get; set; } = "Home";
    [Required, StringLength(300)] public string AddressLine { get; set; } = "";
    [Required, StringLength(60)] public string City { get; set; } = "";
    [StringLength(20)] public string? PostalCode { get; set; }
    [StringLength(30)] public string? Phone { get; set; }
    public bool IsDefault { get; set; }
}
public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Range(1,5)] public int Rating { get; set; }
    [Required, StringLength(1000)] public string Comment { get; set; } = "";
    public bool IsApproved { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
