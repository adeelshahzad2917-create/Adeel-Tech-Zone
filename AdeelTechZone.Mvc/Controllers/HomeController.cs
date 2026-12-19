using AdeelTechZone.Mvc.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AdeelTechZone.Mvc.Controllers;
public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Products.Include(x=>x.Category).Where(x=>x.IsActive && x.IsFeatured).OrderBy(x=>x.Name).Take(8).ToListAsync());
    public IActionResult Error() => View();
}