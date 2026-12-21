using AdeelTechZone.Mvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AdeelTechZone.Mvc.Data;
public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        if (!await db.Categories.AnyAsync())
        {
            var names = new[] { "Smartphones", "Audio", "Accessories", "Networking" };
            foreach (var name in names) db.Categories.Add(new Category { Name = name });
            await db.SaveChangesAsync();
        }
        if (!await db.Products.AnyAsync())
        {
            var categories = await db.Categories.ToDictionaryAsync(x => x.Name, x => x.Id);
            var rows = new (string name,string category,decimal price,decimal old,int stock,string image,string description,bool featured)[]
            {
                ("M10 Wireless Earbuds","Audio",1600,2200,18,"/images/M10-Wireless-Bluetooth-Earphones.jpg","Wireless listening for everyday use.",true),
                ("Oppo Reno 2","Smartphones",25000,28500,7,"/images/oppo-reno2.jpg","A stylish smartphone for daily productivity.",true),
                ("Vivo Y20","Smartphones",25000,27000,10,"/images/Untitled-design-21.png","A dependable everyday smartphone.",true),
                ("AWA-76 Handsfree","Audio",250,400,35,"/images/S42c2eaedb1de42a7a7fa2bc326cae7a1o.jpg","Lightweight wired handsfree.",false),
                ("iPhone 15 Pro Pouch","Accessories",250,350,22,"/images/PC-TM10_2_bc207450-fdc2-461e-8b33-2d531cce9b9b.png","Protective phone pouch.",false),
                ("Wi-Fi Router 2","Networking",2000,2600,12,"/images/dir1750front_wifi2.png","Reliable home wireless connectivity.",true),
                ("Wireless N Router","Networking",2000,2400,9,"/images/png-transparent-wireless-router-dsl-modem-ieee-802-11n-2009-wifi-angle-electronics-electronic-device.png","Compact home networking device.",false),
                ("Mobile Accessories Kit","Accessories",1200,1500,15,"/images/mobile-phone-accessories-icons-vector-18045627.jpg","Useful mobile accessories.",false),
                ("Apple Audio Collection","Audio",8500,9900,5,"/images/apple-logo-sits-centrally-flanked-over-ear-headphones-left-electronic-devices-accessories-arranged-white-428433395.jpg","Audio accessories for your setup.",true),
                ("Mobile Essentials","Accessories",950,1200,20,"/images/logo-mobile-products-mobile-products_1189726-5309.jpg","Everyday mobile essentials.",false),
                ("Smart Tech Bundle","Accessories",1800,2200,11,"/images/buy-cell-phone-accessories-display-screens-for-lg-l30-mobile-accessories-banner-11562891706dozv7mcvbx.png","A handy selection of tech accessories.",false),
                ("Home Network Device","Networking",3200,3800,8,"/images/pngtree-wireless-router-with-three-antennas-and-a-wifi-signal-icon-on-png-image_15326269.png","A connected home networking device.",false)
            };
            foreach (var p in rows) db.Products.Add(new Product { Name=p.name, CategoryId=categories[p.category], Price=p.price, CompareAtPrice=p.old, Stock=p.stock, ImageUrl=p.image, Description=p.description, IsFeatured=p.featured });
            await db.SaveChangesAsync();
        }
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync("Admin")) await roles.CreateAsync(new IdentityRole("Admin"));
        if (!await roles.RoleExistsAsync("Customer")) await roles.CreateAsync(new IdentityRole("Customer"));
        var config = services.GetRequiredService<IConfiguration>();
        var email = config["Admin:Email"] ?? Environment.GetEnvironmentVariable("ADMIN_EMAIL");
        var password = config["Admin:Password"] ?? Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await users.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName=email, Email=email, EmailConfirmed=true, FullName="Store Administrator" };
                var createResult = await users.CreateAsync(admin, password);
                if (!createResult.Succeeded)
                {
                    var reasons = string.Join("; ", createResult.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"Could not create the configured administrator account: {reasons}");
                }
            }

            if (!await users.IsInRoleAsync(admin,"Admin"))
            {
                var roleResult = await users.AddToRoleAsync(admin,"Admin");
                if (!roleResult.Succeeded)
                    throw new InvalidOperationException("Could not assign the Admin role to the configured administrator account.");
            }
        }
    }
}