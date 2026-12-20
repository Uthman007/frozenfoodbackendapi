using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sabel.Api.Data;
using Sabel.Api.Models;

namespace Sabel.Api.Seed;

public static class DatabaseSeeder
{
    private static readonly string[][] Catalog =
    [
        ["seafood", "Frozen Seafood", "herring|Herring (Shawa)|3500", "titus|Titus|9000", "agentina|Agentina|4500", "horse-mackerel|Horse Mackerel (Kote)|5300", "mullet|Mullet|4000", "croaker|Croaker|5500", "big-hake|Big Hake|4600", "small-hake|Small Hake (Panla)|2800", "sardine|Sardine|2600", "red-pacu|Red Pacu (owere)|4000", "tilapia|Tilapia|4000", "rock-fish|Rock Fish|0"],
        ["processed-protein", "Frozen Processed Protein", "sausage|Sausage (hot dog)|2000"],
        ["red-meat", "Frozen Red Meat", "beef|Beef|0", "goat-meat|Goat Meat|0", "assorted-meat|Assorted Meat|0"],
        ["poultry", "Frozen Poultry", "chicken|Chicken|4800", "turkey|Turkey|8500", "chicken-head-feet|Chicken Head and Feet|2200", "chicken-gizzard|Chicken Gizzard|5000", "chicken-wings|Chicken Wings|8000", "chicken-neck|Chicken Neck|2500", "turkey-midwings|Turkey Midwings|9500", "turkey-gizzards|Turkey Gizzards|0", "turkey-finger|Turkey Finger|7500"]
    ];

    private static readonly Dictionary<string, string> Images = new()
    {
        ["herring"] = "https://baracudaseafoods.stalliongroup.com.ng/assets/images/herring-3-363x137.png",
        ["titus"] = "https://baracudaseafoods.stalliongroup.com.ng/assets/images/mackrelfish-500x137.png",
        ["agentina"] = "https://commons.wikimedia.org/wiki/Special:FilePath/Argentina_silus.JPG",
        ["horse-mackerel"] = "https://baracudaseafoods.stalliongroup.com.ng/assets/images/hors-mackerel-1-676x338.jpeg",
        ["mullet"] = "https://icedbybryren.com/assets/images/products/mullet_fish_d1000f95b9f57b94.jpg",
        ["croaker"] = "https://baracudaseafoods.stalliongroup.com.ng/assets/images/croakerfishimage-shutterstock-676x431.jpeg",
        ["big-hake"] = "https://baracudaseafoods.stalliongroup.com.ng/assets/images/hake-fish-276x123.jpeg",
        ["small-hake"] = "https://icedbybryren.com/assets/images/products/panla-hake-fish_0ac84c61ba9f6a45.jpg",
        ["sardine"] = "https://icedbybryren.com/assets/images/products/herring_fish_c68d3bcffc15faeb.jpg",
        ["red-pacu"] = "https://pub-6ba68a10a98a40c6a85e43fe65c9e11f.r2.dev/products/41/44fb6b04c88d4ad08397b23e807de4d4/original.jpeg",
        ["tilapia"] = "https://baracudaseafoods.stalliongroup.com.ng/assets/images/tilapia-fish-shutterstock-676x367.jpeg",
        ["rock-fish"] = "https://content.hhfreshfish.com/products/b74c441a-63bf4de85e663a6d3210566d-img-6197.jpg",
        ["sausage"] = "https://res.cloudinary.com/djcfx63mn/image/upload/f_auto,q_auto,c_limit,w_1200/v1780932483/chicken-fish/products/jjyzxjn5axuxeu8ijofq.jpg",
        ["beef"] = "https://res.cloudinary.com/wqygf1pk/image/upload/v1786806813/products/bdac5eqxrhxnxqbetyad.jpg",
        ["goat-meat"] = "https://res.cloudinary.com/wqygf1pk/image/upload/v1786807694/products/xpfsosxo8bwc37txief9.jpg",
        ["assorted-meat"] = "https://cdn1.zohoecommerce.com/product-images/Assorted.jpg/2960189000039000065/400x400?storefront_domain=www.meatmadamng.com",
        ["chicken"] = "https://fevilon.ng/storage/products/eUnYMmsCxEBLVRxVkUJb4VYrVpM11U35zwFt3pl0.jpg",
        ["turkey"] = "https://res.cloudinary.com/djcfx63mn/image/upload/f_auto,q_auto,c_limit,w_1200/v1780100422/chicken-fish/products/bu2pe2et2j6xn7inyq3q.jpg",
        ["chicken-head-feet"] = "https://icedbybryren.com/assets/images/products/chicken-heads-and-feet-pre-packed_d109b47dc109d846.jpg",
        ["chicken-gizzard"] = "https://fevilon.ng/storage/products/NmSbBQw9cAMBldAdBI9ZlmsspiC3qFdrKzcrIvZT.jpg",
        ["chicken-wings"] = "https://res.cloudinary.com/djcfx63mn/image/upload/f_auto,q_auto,c_limit,w_1200/v1780076457/chicken-fish/products/epjy4zxgvay8uu7ux0od.jpg",
        ["chicken-neck"] = "https://icedbybryren.com/assets/images/products/1001138824_332339ed5f59a844.jpg",
        ["turkey-midwings"] = "https://www.damaco-group.com/sites/default/files/styles/product_teaser/public/images-src/products/2019-09/turkey_midwing.jpg?itok=SEeRDSq3",
        ["turkey-gizzards"] = "https://res.cloudinary.com/djcfx63mn/image/upload/f_auto,q_auto,c_limit,w_1200/v1780099186/chicken-fish/products/omcavbmwkrdog7mv8ol5.jpg",
        ["turkey-finger"] = "https://res.cloudinary.com/djcfx63mn/image/upload/f_auto,q_auto,c_limit,w_1200/v1780076412/chicken-fish/products/x8wklxlnxc8cpuuuuf08.jpg"
    };

    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SabelDbContext>();
        await db.Database.EnsureCreatedAsync();
        if (!await db.ProductGroups.AnyAsync())
        {
            for (var groupIndex = 0; groupIndex < Catalog.Length; groupIndex++)
            {
                var row = Catalog[groupIndex];
                db.ProductGroups.Add(new ProductGroup { Id = row[0], Name = row[1], SortOrder = groupIndex });
                for (var i = 2; i < row.Length; i++)
                {
                    var parts = row[i].Split('|');
                    db.Products.Add(new Product
                    {
                        Id = parts[0], Name = parts[1], Price = decimal.Parse(parts[2]), GroupId = row[0],
                        ImageUrl = Images[parts[0]], Badge = parts[0] == "chicken-wings" ? "FAMILY FAVOURITE" : null,
                        SortOrder = i - 2
                    });
                }
            }
            await db.SaveChangesAsync();
        }

        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        if (!await roles.RoleExistsAsync("Admin")) await roles.CreateAsync(new IdentityRole("Admin"));
        var email = configuration["BootstrapAdmin:Email"];
        var password = configuration["BootstrapAdmin:Password"];
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password))
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await users.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, FullName = "Sabel Administrator" };
                var result = await users.CreateAsync(admin, password);
                if (!result.Succeeded) throw new InvalidOperationException($"Could not create bootstrap admin: {string.Join("; ", result.Errors.Select(x => x.Description))}");
            }
            if (!await users.IsInRoleAsync(admin, "Admin")) await users.AddToRoleAsync(admin, "Admin");
        }
    }
}
