using System.Security.Claims;
using AdeelTechZone.Mvc.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AdeelTechZone.Mvc.Controllers;
[Authorize]
public class OrdersController(ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index(){var uid=User.FindFirstValue(ClaimTypes.NameIdentifier);return View(await db.Orders.Include(x=>x.Items).Where(x=>x.UserId==uid).OrderByDescending(x=>x.CreatedAtUtc).ToListAsync());}
    public async Task<IActionResult> Details(int id){var uid=User.FindFirstValue(ClaimTypes.NameIdentifier);var order=await db.Orders.Include(x=>x.Items).SingleOrDefaultAsync(x=>x.Id==id&&x.UserId==uid);return order is null?NotFound():View(order);}
}