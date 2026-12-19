using AdeelTechZone.Mvc.Data;
using AdeelTechZone.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AdeelTechZone.Mvc.Controllers;
[Authorize(Roles="Admin")]
public class AdminController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index(){ViewBag.Products=await db.Products.CountAsync();ViewBag.Orders=await db.Orders.CountAsync();ViewBag.Customers=await db.Users.CountAsync();ViewBag.Pending=await db.Orders.CountAsync(x=>x.Status==OrderStatus.Pending);return View(await db.Orders.Include(x=>x.Items).OrderByDescending(x=>x.CreatedAtUtc).Take(20).ToListAsync());}
    public async Task<IActionResult> Products()=>View(await db.Products.Include(x=>x.Category).OrderBy(x=>x.Name).ToListAsync());
    [HttpGet] public async Task<IActionResult> EditProduct(int? id){ViewBag.Categories=await db.Categories.OrderBy(x=>x.Name).ToListAsync();return View(id is null?new Product():await db.Products.FindAsync(id)??new Product());}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> EditProduct(Product product){if(!ModelState.IsValid){ViewBag.Categories=await db.Categories.ToListAsync();return View(product);}if(product.Id==0)db.Products.Add(product);else db.Products.Update(product);await db.SaveChangesAsync();return RedirectToAction(nameof(Products));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ToggleProduct(int id){var p=await db.Products.FindAsync(id);if(p is not null){p.IsActive=!p.IsActive;await db.SaveChangesAsync();}return RedirectToAction(nameof(Products));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> UpdateOrder(int id,OrderStatus status){var o=await db.Orders.FindAsync(id);if(o is not null){o.Status=status;await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}