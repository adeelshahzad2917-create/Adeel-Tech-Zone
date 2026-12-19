using System.Security.Claims;
using AdeelTechZone.Mvc.Data;
using AdeelTechZone.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace AdeelTechZone.Mvc.Controllers;
[Authorize]
public class ProfileController(UserManager<ApplicationUser> users,ApplicationDbContext db):Controller
{
    public async Task<IActionResult> Index(){var user=await users.GetUserAsync(User);ViewBag.Addresses=await db.CustomerAddresses.Where(x=>x.UserId==user!.Id).OrderByDescending(x=>x.IsDefault).ToListAsync();return View(user);}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Update(string fullName,string phoneNumber){var user=await users.GetUserAsync(User);user!.FullName=fullName;user.PhoneNumber=phoneNumber;var result=await users.UpdateAsync(user);if(!result.Succeeded)foreach(var e in result.Errors)ModelState.AddModelError("",e.Description);TempData[result.Succeeded?"Success":"Error"]=result.Succeeded?"Profile updated.":"Profile could not be updated.";return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> AddAddress(string label,string addressLine,string city,string? postalCode,string? phone){var user=await users.GetUserAsync(User);if(string.IsNullOrWhiteSpace(addressLine)||string.IsNullOrWhiteSpace(city)){TempData["Error"]="Address and city are required.";return RedirectToAction(nameof(Index));}var first=!await db.CustomerAddresses.AnyAsync(x=>x.UserId==user!.Id);db.CustomerAddresses.Add(new CustomerAddress{UserId=user!.Id,Label=label,AddressLine=addressLine,City=city,PostalCode=postalCode,Phone=phone,IsDefault=first});await db.SaveChangesAsync();return RedirectToAction(nameof(Index));}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> DeleteAddress(int id){var user=await users.GetUserAsync(User);var address=await db.CustomerAddresses.SingleOrDefaultAsync(x=>x.Id==id&&x.UserId==user!.Id);if(address is not null){db.Remove(address);await db.SaveChangesAsync();}return RedirectToAction(nameof(Index));}
}