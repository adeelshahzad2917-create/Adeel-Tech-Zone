using AdeelTechZone.Mvc.Data;
using AdeelTechZone.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AdeelTechZone.Mvc.Controllers;
[Authorize(Roles="Admin")]
public class AdminController(ApplicationDbContext db,IWebHostEnvironment env):Controller
{
    public async Task<IActionResult> Index(){ViewBag.Products=await db.Products.CountAsync();ViewBag.Orders=await db.Orders.CountAsync();ViewBag.Customers=await db.Users.CountAsync();ViewBag.Pending=await db.Orders.CountAsync(x=>x.Status==OrderStatus.Pending);ViewBag.Sales=await db.Orders.Where(x=>x.Status!=OrderStatus.Cancelled).SumAsync(x=>(decimal?)x.Total)??0m;return View(await db.Orders.Include(x=>x.Items).OrderByDescending(x=>x.CreatedAtUtc).Take(20).ToListAsync());}
    public async Task<IActionResult> Products()=>View(await db.Products.Include(x=>x.Category).OrderBy(x=>x.Name).ToListAsync());
    [HttpGet] public async Task<IActionResult> EditProduct(int? id){ViewBag.Categories=await db.Categories.OrderBy(x=>x.Name).ToListAsync();return View(id is null?new Product():await db.Products.FindAsync(id)??new Product());}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> EditProduct(Product product,IFormFile? imageFile)
    {
        if(imageFile is { Length: > 0 })
        {
            var ext=Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            var allowed=new[]{".jpg",".jpeg",".png",".webp"};
            if(!allowed.Contains(ext)||imageFile.Length>5*1024*1024)ModelState.AddModelError("","Image must be JPG, PNG or WEBP and no larger than 5 MB.");
            else
            {
                var folder=Path.Combine(env.WebRootPath,"uploads");Directory.CreateDirectory(folder);
                var name=$"{Guid.NewGuid():N}{ext}";await using var stream=System.IO.File.Create(Path.Combine(folder,name));await imageFile.CopyToAsync(stream);product.ImageUrl="/uploads/"+name;
            }
        }
        if(!ModelState.IsValid){ViewBag.Categories=await db.Categories.ToListAsync();return View(product);}
        if(product.Id==0)db.Products.Add(product);else db.Products.Update(product);await db.SaveChangesAsync();return RedirectToAction(nameof(Products));
    }
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ToggleProduct(int id){var p=await db.Products.FindAsync(id);if(p is not null){p.IsActive=!p.IsActive;await db.SaveChangesAsync();}return RedirectToAction(nameof(Products));}
    public async Task<IActionResult> Categories()=>View(await db.Categories.Include(x=>x.Products).OrderBy(x=>x.Name).ToListAsync());
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> SaveCategory(int? id,string name){if(string.IsNullOrWhiteSpace(name)||name.Length>60){TempData["Error"]="Category name is required (max 60 characters).";return RedirectToAction(nameof(Categories));}Category? c=id.HasValue?await db.Categories.FindAsync(id):null;if(c is null)db.Categories.Add(new Category{Name=name.Trim()});else c.Name=name.Trim();await db.SaveChangesAsync();return RedirectToAction(nameof(Categories));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> DeleteCategory(int id){var c=await db.Categories.Include(x=>x.Products).SingleOrDefaultAsync(x=>x.Id==id);if(c is not null&&c.Products.Count==0)db.Categories.Remove(c);else TempData["Error"]="Move or remove this category's products before deleting it.";await db.SaveChangesAsync();return RedirectToAction(nameof(Categories));}
    public async Task<IActionResult> Reviews()=>View(await db.Reviews.Include(x=>x.Product).Include(x=>x.User).OrderByDescending(x=>x.CreatedAtUtc).ToListAsync());
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> ModerateReview(int id,bool approve){var review=await db.Reviews.FindAsync(id);if(review is not null){if(approve)review.IsApproved=true;else db.Reviews.Remove(review);await db.SaveChangesAsync();}return RedirectToAction(nameof(Reviews));}
    public async Task<IActionResult> Customers()=>View(await db.Users.OrderBy(x=>x.Email).ToListAsync());
    public async Task<IActionResult> Reports(){ViewBag.TotalSales=await db.Orders.Where(x=>x.Status!=OrderStatus.Cancelled).SumAsync(x=>(decimal?)x.Total)??0m;ViewBag.OrderCount=await db.Orders.CountAsync();ViewBag.ProductSales=await db.OrderItems.Where(x=>x.Order != null && x.Order.Status != OrderStatus.Cancelled).GroupBy(x=>x.ProductName).Select(g=>new ProductSalesRow{ProductName=g.Key,Units=g.Sum(x=>x.Quantity),Revenue=g.Sum(x=>x.UnitPrice*x.Quantity)}).OrderByDescending(x=>x.Revenue).ToListAsync();return View();}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> UpdateOrder(int id,OrderStatus status)
    {
        var o=await db.Orders.Include(x=>x.Items).SingleOrDefaultAsync(x=>x.Id==id);
        if(o is not null && o.Status!=status)
        {
            if(status==OrderStatus.Cancelled && o.Status!=OrderStatus.Cancelled)
                foreach(var item in o.Items){var p=await db.Products.FindAsync(item.ProductId);if(p is not null)p.Stock+=item.Quantity;}
            else if(o.Status==OrderStatus.Cancelled && status!=OrderStatus.Cancelled)
            {
                foreach(var item in o.Items){var p=await db.Products.FindAsync(item.ProductId);if(p is null||p.Stock<item.Quantity){TempData["Error"]="Order cannot be reopened because stock is insufficient.";return RedirectToAction(nameof(Index));}}
                foreach(var item in o.Items){var p=await db.Products.FindAsync(item.ProductId);p!.Stock-=item.Quantity;}
            }
            o.Status=status;await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}