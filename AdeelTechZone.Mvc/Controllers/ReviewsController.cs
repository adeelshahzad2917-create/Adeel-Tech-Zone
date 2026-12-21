using System.Security.Claims;
using AdeelTechZone.Mvc.Data;
using AdeelTechZone.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AdeelTechZone.Mvc.Controllers;
[Authorize]
public class ReviewsController(ApplicationDbContext db):Controller
{
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(int productId,int rating,string comment)
    {
        var uid=User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var purchased=await db.Orders.AnyAsync(o=>o.UserId==uid&&o.Status!=OrderStatus.Cancelled&&o.Items.Any(i=>i.ProductId==productId));
        if(!purchased){TempData["Error"]="Reviews are available to customers who purchased this product.";return RedirectToAction("Details","Store",new{id=productId});}
        if(rating<1||rating>5||string.IsNullOrWhiteSpace(comment)||comment.Length>1000){TempData["Error"]="Please provide a 1–5 rating and a comment under 1,000 characters.";return RedirectToAction("Details","Store",new{id=productId});}
        var existing=await db.Reviews.SingleOrDefaultAsync(x=>x.ProductId==productId&&x.UserId==uid);
        if(existing is null)db.Reviews.Add(new Review{ProductId=productId,UserId=uid,Rating=rating,Comment=comment.Trim()});
        else{existing.Rating=rating;existing.Comment=comment.Trim();existing.IsApproved=false;}
        await db.SaveChangesAsync();TempData["Success"]="Review submitted for admin moderation.";return RedirectToAction("Details","Store",new{id=productId});
    }
}