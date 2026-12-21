using System.ComponentModel.DataAnnotations;
using AdeelTechZone.Mvc.Models;
using Xunit;

namespace AdeelTechZone.Tests;
public class StoreModelTests
{
    [Fact]
    public void CartLine_CalculatesLineTotal()
    {
        var line = new CartLine(1, "Wireless Earbuds", 1500m, null, 3, 10);
        Assert.Equal(4500m, line.LineTotal);
    }

    [Fact]
    public void Product_RejectsNegativePrice()
    {
        var product = new Product { Name = "Test item", Description = "Test description", Price = -1m, Stock = 1, CategoryId = 1 };
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(product, new ValidationContext(product), results, true);
        Assert.False(valid);
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(Product.Price)));
    }

    [Fact]
    public void Product_RequiresName()
    {
        var product = new Product { Name = "", Description = "Description", Price = 100m, Stock = 1, CategoryId = 1 };
        var results = new List<ValidationResult>();
        Assert.False(Validator.TryValidateObject(product, new ValidationContext(product), results, true));
    }

    [Fact]
    public void NewOrder_UsesCashOnDeliveryAndUnpaidStatus()
    {
        var order = new Order();
        Assert.Equal("Cash on Delivery", order.PaymentMethod);
        Assert.Equal("Unpaid", order.PaymentStatus);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void OrderStatuses_ContainFulfilmentLifecycle()
    {
        Assert.Contains(OrderStatus.Pending, Enum.GetValues<OrderStatus>());
        Assert.Contains(OrderStatus.Processing, Enum.GetValues<OrderStatus>());
        Assert.Contains(OrderStatus.Shipped, Enum.GetValues<OrderStatus>());
        Assert.Contains(OrderStatus.Delivered, Enum.GetValues<OrderStatus>());
        Assert.Contains(OrderStatus.Cancelled, Enum.GetValues<OrderStatus>());
    }
}