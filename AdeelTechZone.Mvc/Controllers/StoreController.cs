using AdeelTechZone.Mvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AdeelTechZone.Mvc.Controllers;
public class StoreController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? q,int? category,string? sort="featured")
    {
        var query=db.Products.Include(x=>x.Category).Where(x=>x.IsActive).AsQueryable();
        if(!string.IsNullOrWhiteSpace(q)) query=query.Where(x=>x.Name.Contains(q)||x.Description.Contains(q));
        if(category.HasValue) query=query.Where(x=>x.CategoryId==category);
        query=sort switch { "price-low"=>query.OrderBy(x=>x.Price), "price-high"=>query.OrderByDescending(x=>x.Price), "name"=>query.OrderBy(x=>x.Name), _=>query.OrderByDescending(x=>x.IsFeatured).ThenBy(x=>x.Name) };
        ViewBag.Categories=await db.Categories.OrderBy(x=>x.Name).ToListAsync(); ViewBag.Query=q; ViewBag.Category=category; ViewBag.Sort=sort;
        return View(await query.ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var product=await db.Products.Include(x=>x.Category).SingleOrDefaultAsync(x=>x.Id==id&&x.IsActive);
        if(product is null)return NotFound();\n        ViewBag.Reviews=await db.Reviews.Include(x=>x.User).Where(x=>x.ProductId==id&&x.IsApproved).OrderByDescending(x=>x.CreatedAtUtc).ToListAsync();\n        return View(product);
    }
}