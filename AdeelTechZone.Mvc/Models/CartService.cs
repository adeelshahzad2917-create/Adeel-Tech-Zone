using System.Text.Json;
using AdeelTechZone.Mvc.Data;
using Microsoft.EntityFrameworkCore;

namespace AdeelTechZone.Mvc.Models;
public record CartLine(int ProductId, string Name, decimal Price, string? ImageUrl, int Quantity, int AvailableStock)
{
    public decimal LineTotal => Price * Quantity;
}
public class CartService(ApplicationDbContext db, IHttpContextAccessor accessor)
{
    private const string Key = "ATZ_CART";
    private ISession Session => accessor.HttpContext!.Session;
    public List<CartLine> Get() => JsonSerializer.Deserialize<List<CartLine>>(Session.GetString(Key) ?? "[]") ?? [];
    private void Save(List<CartLine> lines) => Session.SetString(Key, JsonSerializer.Serialize(lines));
    public async Task AddAsync(int id,int quantity=1)
    {
        var p = await db.Products.SingleOrDefaultAsync(x => x.Id == id && x.IsActive) ?? throw new InvalidOperationException("Product not found.");
        if(p.Stock<1)throw new InvalidOperationException("Product is out of stock.");
        quantity = Math.Clamp(quantity, 1, p.Stock);
        var lines=Get(); var line=lines.FirstOrDefault(x=>x.ProductId==id);
        if (line is null) lines.Add(new CartLine(p.Id,p.Name,p.Price,p.ImageUrl,quantity,p.Stock));
        else { var next=Math.Clamp(line.Quantity + quantity, 1, p.Stock); lines[lines.IndexOf(line)]=line with { Quantity=next, Price=p.Price, AvailableStock=p.Stock }; }
        Save(lines);
    }
    public async Task SetQuantityAsync(int id,int quantity)
    {
        var lines=Get(); var line=lines.FirstOrDefault(x=>x.ProductId==id); if(line is null)return;
        var p=await db.Products.FindAsync(id); if(p is null || quantity<=0 || p.Stock<=0) lines.Remove(line);
        else lines[lines.IndexOf(line)]=line with { Quantity=Math.Clamp(quantity,1,p.Stock), Price=p.Price, AvailableStock=p.Stock };
        Save(lines);
    }
    public void Remove(int id){var lines=Get();lines.RemoveAll(x=>x.ProductId==id);Save(lines);}
    public void Clear()=>Save([]);
}