using System.Data;
using System.Security.Claims;
using AdeelTechZone.Mvc.Data;
using AdeelTechZone.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AdeelTechZone.Mvc.Controllers;
[Authorize]
public class CheckoutController(ApplicationDbContext db,CartService cart) : Controller
{
    [HttpGet] public IActionResult Index(){var lines=cart.Get();if(lines.Count==0)return RedirectToAction("Index","Cart");return View(new CheckoutInput{CustomerName=User.Identity?.Name??"",Email=User.FindFirstValue(ClaimTypes.Email)??"",Items=lines});}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Index(CheckoutInput input)
    {
        var lines=cart.Get();if(lines.Count==0)return RedirectToAction("Index","Cart");
        input.Items=lines;
        if(!ModelState.IsValid)return View(input);
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var ids=lines.Select(x=>x.ProductId).ToList();var products=await db.Products.Where(x=>ids.Contains(x.Id)&&x.IsActive).ToDictionaryAsync(x=>x.Id);
        if(lines.Any(x=>!products.ContainsKey(x.ProductId)||products[x.ProductId].Stock<x.Quantity)){ModelState.AddModelError("","Stock changed. Please review your cart.");return View(input);}
        var subtotal=lines.Sum(line=>products[line.ProductId].Price*line.Quantity);var order=new Order{UserId=User.FindFirstValue(ClaimTypes.NameIdentifier)!,CustomerName=input.CustomerName,Email=input.Email,Phone=input.Phone,ShippingAddress=input.ShippingAddress,DeliveryFee=subtotal>=5000?0:250};
        foreach(var line in lines){var p=products[line.ProductId];p.Stock-=line.Quantity;order.Items.Add(new OrderItem{ProductId=p.Id,ProductName=p.Name,UnitPrice=p.Price,Quantity=line.Quantity});}
        order.Subtotal=subtotal;order.Total=subtotal+order.DeliveryFee;db.Orders.Add(order);await db.SaveChangesAsync();await tx.CommitAsync();cart.Clear();
        return RedirectToAction(nameof(Confirmation),new{id=order.Id});
    }
    public async Task<IActionResult> Confirmation(int id){var order=await db.Orders.Include(x=>x.Items).SingleOrDefaultAsync(x=>x.Id==id&&x.UserId==User.FindFirstValue(ClaimTypes.NameIdentifier));return order is null?NotFound():View(order);}
}
public class CheckoutInput
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(120)] public string CustomerName{get;set;}="";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.EmailAddress] public string Email{get;set;}="";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.Phone] public string Phone{get;set;}="";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(300)] public string ShippingAddress{get;set;}="";
    public List<CartLine> Items{get;set;}=[];
}