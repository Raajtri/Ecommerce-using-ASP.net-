using EcommerceStore.Models;
using Microsoft.AspNetCore.Identity;

namespace EcommerceStore.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.EnsureCreatedAsync();

            // Seed roles
            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Seed admin user
            var adminEmail = "admin@ecommerce.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Seed categories
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new() { Name = "Electronics", Description = "Electronic devices and gadgets" },
                    new() { Name = "Clothing", Description = "Men's and Women's clothing" },
                    new() { Name = "Books", Description = "Physical and digital books" },
                    new() { Name = "Home & Garden", Description = "Home improvement and garden supplies" }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // Seed products
            if (!context.Products.Any())
            {
                var electronics = context.Categories.First(c => c.Name == "Electronics");
                var clothing = context.Categories.First(c => c.Name == "Clothing");
                var books = context.Categories.First(c => c.Name == "Books");
                var home = context.Categories.First(c => c.Name == "Home & Garden");

                var products = new List<Product>
                {
                    new() { Name = "Wireless Headphones", Description = "High-quality Bluetooth headphones with noise cancellation.", Price = 79.99m, ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&h=300&fit=crop", CategoryId = electronics.Id, Stock = 50 },
                    new() { Name = "Smartphone Stand", Description = "Adjustable aluminum stand for phones and tablets.", Price = 24.99m, ImageUrl = "https://images.unsplash.com/photo-1586105449897-20b5efeb3233?w=400&h=300&fit=crop", CategoryId = electronics.Id, Stock = 100 },
                    new() { Name = "USB-C Hub", Description = "7-in-1 USB-C hub with HDMI, USB 3.0, and SD card reader.", Price = 49.99m, ImageUrl = "https://images.unsplash.com/photo-1625842268584-8f3296236761?w=400&h=300&fit=crop", CategoryId = electronics.Id, Stock = 75 },
                    new() { Name = "Cotton T-Shirt", Description = "Comfortable 100% cotton t-shirt in multiple colors.", Price = 19.99m, ImageUrl = "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400&h=300&fit=crop", CategoryId = clothing.Id, Stock = 200 },
                    new() { Name = "Denim Jeans", Description = "Classic fit denim jeans with stretch comfort.", Price = 49.99m, ImageUrl = "https://images.unsplash.com/photo-1542272604-787c3835535d?w=400&h=300&fit=crop", CategoryId = clothing.Id, Stock = 150 },
                    new() { Name = "Running Shoes", Description = "Lightweight running shoes with cushioned sole.", Price = 89.99m, ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400&h=300&fit=crop", CategoryId = clothing.Id, Stock = 80 },
                    new() { Name = "C# in Depth", Description = "Comprehensive guide to C# programming language.", Price = 39.99m, ImageUrl = "https://images.unsplash.com/photo-1532012197267-da84d127e765?w=400&h=300&fit=crop", CategoryId = books.Id, Stock = 60 },
                    new() { Name = "Clean Code", Description = "A handbook of agile software craftsmanship.", Price = 34.99m, ImageUrl = "https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=400&h=300&fit=crop", CategoryId = books.Id, Stock = 45 },
                    new() { Name = "Garden Tool Set", Description = "5-piece stainless steel garden tool set.", Price = 29.99m, ImageUrl = "https://images.unsplash.com/photo-1416879595882-3373a0480b5b?w=400&h=300&fit=crop", CategoryId = home.Id, Stock = 90 },
                    new() { Name = "LED Desk Lamp", Description = "Adjustable LED desk lamp with 3 brightness levels.", Price = 34.99m, ImageUrl = "https://images.unsplash.com/photo-1507473885765-e6ed057ab6fe?w=400&h=300&fit=crop", CategoryId = home.Id, Stock = 120 },
                };
                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}
