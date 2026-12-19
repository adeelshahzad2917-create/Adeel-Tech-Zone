using AdeelTechZone.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
namespace AdeelTechZone.Mvc.Controllers;
public class CartController(CartService cart) : Controller
{
    public IActionResult Index()=>View(cart.Get());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Add(int productId,int quantity=1){try{await cart.AddAsync(productId,quantity);TempData["Success"]="Product added to your cart.";}catch(InvalidOperationException){TempData["Error"]="This product is currently unavailable.";}return RedirectToAction("Index","Store");}
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Update(int productId,int quantity){await cart.SetQuantityAsync(productId,quantity);return RedirectToAction(nameof(Index));}
    [HttpPost, ValidateAntiForgeryToken] public IActionResult Remove(int productId){cart.Remove(productId);return RedirectToAction(nameof(Index));}
}