using FlowerShop.Models.Entities;
using FlowerShop.Models.Enums;

namespace FlowerShop.Data;

public static class SeedData
{
    public static void Seed(AppDbContext db)
    {
        db.Database.EnsureCreated();

        SeedUsers(db);
        var categories = SeedCategories(db);
        SeedProducts(db, categories);
        SeedDiscounts(db);
        SeedReviews(db);
    }

    private static void SeedUsers(AppDbContext db)
    {
        if (db.Users.Any()) return;

        db.Users.AddRange(
            new User
            {
                Name = "Administrator",
                Email = "admin@flowershop.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Name = "Anna Garden",
                Email = "anna@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.Customer,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new User
            {
                Name = "Bob Bloom",
                Email = "bob@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
                Role = UserRole.Customer,
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            }
        );
        db.SaveChanges();
    }

    private static Dictionary<string, Category> SeedCategories(AppDbContext db)
    {
        if (db.Categories.Any())
            return db.Categories.ToDictionary(c => c.Name, c => c);

        var cats = new[]
        {
            new Category { Name = "Roses", Description = "Timeless symbols of love and elegance.", Icon = "bi-flower1" },
            new Category { Name = "Tulips", Description = "Bright, cheerful blooms for any spring occasion.", Icon = "bi-flower2" },
            new Category { Name = "Lilies", Description = "Graceful and fragrant, perfect for special moments.", Icon = "bi-flower3" },
            new Category { Name = "Orchids", Description = "Exotic potted orchids for sophisticated spaces.", Icon = "bi-tree" },
            new Category { Name = "Sunflowers", Description = "Tall, sunny blooms that brighten any room.", Icon = "bi-brightness-high" },
            new Category { Name = "Daisies", Description = "Simple, joyful, and always in style.", Icon = "bi-asterisk" },
            new Category { Name = "Bouquets", Description = "Hand-tied arrangements ready to gift.", Icon = "bi-bag-heart" },
            new Category { Name = "Vases", Description = "Beautiful vessels for your blooms.", Icon = "bi-cup" },
            new Category { Name = "Planters", Description = "Ceramic and terracotta planters for indoor plants.", Icon = "bi-archive" },
            new Category { Name = "Tools", Description = "Professional-grade tools for gardeners and florists.", Icon = "bi-tools" },
            new Category { Name = "Accessories", Description = "Ribbons, wraps, and care essentials.", Icon = "bi-gift" }
        };
        db.Categories.AddRange(cats);
        db.SaveChanges();
        return cats.ToDictionary(c => c.Name, c => c);
    }

    private static void SeedProducts(AppDbContext db, Dictionary<string, Category> cats)
    {
        if (db.Products.Any()) return;

        int c(string name) => cats[name].Id;

        var now = DateTime.UtcNow;
        db.Products.AddRange(
            // Roses
            new Product { Sku = "RO-RED-01", Name = "Red Velvet Rose", Description = "A classic deep-red rose with a velvety texture and rich fragrance.", Price = 4.50m, Stock = 60, Color = "Red", ImageUrl = "https://images.unsplash.com/photo-1494972308805-463bc619d34e?w=600", CategoryId = c("Roses"), IsFeatured = true, CreatedAt = now.AddDays(-40) },
            new Product { Sku = "RO-WHT-01", Name = "Ivory White Rose", Description = "Elegant white rose, perfect for weddings and refined arrangements.", Price = 4.75m, Stock = 40, Color = "White", ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRnmgpkf4h3cIkDi8xjCYGhx6G5B5RUgiqbhw&s", CategoryId = c("Roses"), CreatedAt = now.AddDays(-35) },
            new Product { Sku = "RO-PNK-01", Name = "Blush Pink Rose", Description = "Soft pink rose with delicate petals — a romantic choice.", Price = 4.50m, Stock = 50, Color = "Pink", ImageUrl = "https://images.unsplash.com/photo-1518895949257-7621c3c786d7?w=600", CategoryId = c("Roses"), CreatedAt = now.AddDays(-30) },
            new Product { Sku = "RO-YLW-01", Name = "Golden Sunshine Rose", Description = "Bright yellow rose symbolizing friendship and warmth.", Price = 4.60m, Stock = 25, Color = "Yellow", ImageUrl = "https://flowerscuddles.com/cdn/shop/files/Yellow_roses_bouquet.jpg?v=1742873192&width=640", CategoryId = c("Roses"), CreatedAt = now.AddDays(-22) },

            // Tulips
            new Product { Sku = "TU-PNK-01", Name = "Spring Pink Tulip", Description = "Slender pink tulip from Dutch growers, sold by the stem.", Price = 3.20m, Stock = 80, Color = "Pink", ImageUrl = "https://images.unsplash.com/photo-1520763185298-1b434c919102?w=600", CategoryId = c("Tulips"), CreatedAt = now.AddDays(-20) },
            new Product { Sku = "TU-YLW-01", Name = "Lemon Yellow Tulip", Description = "Cheerful yellow tulip that brightens any vase.", Price = 3.20m, Stock = 4, Color = "Yellow", ImageUrl = "https://images.unsplash.com/photo-1587814213271-7a6625b76c33?w=600", CategoryId = c("Tulips"), CreatedAt = now.AddDays(-18) },
            new Product { Sku = "TU-RED-01", Name = "Crimson Tulip Bundle", Description = "Bundle of 10 deep-red tulips, ready to display.", Price = 22.00m, Stock = 15, Color = "Red", ImageUrl = "https://floralarose.com/wp-content/uploads/2026/02/2.jpg", CategoryId = c("Tulips"), IsFeatured = true, CreatedAt = now.AddDays(-12) },

            // Lilies
            new Product { Sku = "LI-WHT-01", Name = "Casablanca White Lily", Description = "Large fragrant white lily ideal for ceremonies.", Price = 6.00m, Stock = 25, Color = "White", ImageUrl = "https://images.unsplash.com/photo-1565011523534-747a8601f10a?w=600", CategoryId = c("Lilies"), CreatedAt = now.AddDays(-25) },
            new Product { Sku = "LI-ORG-01", Name = "Tiger Lily", Description = "Striking orange lily with distinctive dark spots.", Price = 5.80m, Stock = 18, Color = "Orange", ImageUrl = "https://images.unsplash.com/photo-1597055181449-b3979481b3e6?w=600", CategoryId = c("Lilies"), CreatedAt = now.AddDays(-9) },

            // Orchids
            new Product { Sku = "OR-PUR-01", Name = "Purple Phalaenopsis", Description = "Elegant potted orchid in deep purple — blooms last 8-12 weeks.", Price = 28.00m, Stock = 10, Color = "Purple", ImageUrl = "https://images.unsplash.com/photo-1566896546931-c47ff5fbe5b0?w=600", CategoryId = c("Orchids"), IsFeatured = true, CreatedAt = now.AddDays(-7) },
            new Product { Sku = "OR-WHT-01", Name = "White Moth Orchid", Description = "Pristine white phalaenopsis in a ceramic pot.", Price = 32.00m, Stock = 6, Color = "White", ImageUrl = "https://www.joyusgarden.com/wp-content/uploads/2015/09/P1050938_new.jpg", CategoryId = c("Orchids"), CreatedAt = now.AddDays(-6) },

            // Sunflowers
            new Product { Sku = "SU-YLW-01", Name = "Giant Sunflower", Description = "Tall, bright sunflower head — sold individually.", Price = 5.50m, Stock = 35, Color = "Yellow", ImageUrl = "https://images.unsplash.com/photo-1597848212624-a19eb35e2651?w=600", CategoryId = c("Sunflowers"), CreatedAt = now.AddDays(-14) },
            new Product { Sku = "SU-MIX-01", Name = "Sunflower Trio", Description = "Set of 3 sunflowers, perfect for a centerpiece.", Price = 14.99m, Stock = 12, Color = "Yellow", ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS8zZLk5BhGgAh2gJSzMaarRHZl30Kf3BQcYw&s", CategoryId = c("Sunflowers"), CreatedAt = now.AddDays(-11) },

            // Daisies
            new Product { Sku = "DA-WHT-01", Name = "White Gerbera Daisy", Description = "Classic white gerbera with a sunny yellow center.", Price = 3.80m, Stock = 45, Color = "White", ImageUrl = "https://images.unsplash.com/photo-1561181286-d3fee7d55364?w=600", CategoryId = c("Daisies"), CreatedAt = now.AddDays(-13) },
            new Product { Sku = "DA-PNK-01", Name = "Pink Gerbera Daisy", Description = "Vibrant pink gerbera — guaranteed smiles.", Price = 3.80m, Stock = 28, Color = "Pink", ImageUrl = "https://images.unsplash.com/photo-1496738075368-15d4b6e69ad7?w=600", CategoryId = c("Daisies"), CreatedAt = now.AddDays(-10) },

            // Bouquets
            new Product { Sku = "BQ-MIX-01", Name = "Garden Mixed Bouquet", Description = "Seasonal mixed bouquet, hand-tied. Composition varies.", Price = 24.99m, Stock = 14, Color = "Mixed", ImageUrl = "https://images.unsplash.com/photo-1487530811176-3780de880c2d?w=600", CategoryId = c("Bouquets"), IsFeatured = true, CreatedAt = now.AddDays(-8) },
            new Product { Sku = "BQ-ROM-01", Name = "Romance Bouquet", Description = "Red roses with eucalyptus and baby's breath, gift-wrapped.", Price = 39.99m, Stock = 8, Color = "Red", ImageUrl = "https://images.unsplash.com/photo-1561181286-d3fee7d55364?w=600", CategoryId = c("Bouquets"), IsFeatured = true, CreatedAt = now.AddDays(-5) },
            new Product { Sku = "BQ-WED-01", Name = "Wedding Cascade Bouquet", Description = "Elegant cascading bouquet of white lilies, roses, and greenery.", Price = 89.00m, Stock = 4, Color = "White", ImageUrl = "https://images.unsplash.com/photo-1519378058457-4c29a0a2efac?w=600", CategoryId = c("Bouquets"), CreatedAt = now.AddDays(-3) },

            // Vases
            new Product { Sku = "VS-GLS-01", Name = "Clear Glass Vase 30cm", Description = "Tall cylindrical glass vase, dishwasher safe.", Price = 18.50m, Stock = 30, Color = "Clear", ImageUrl = "https://images.unsplash.com/photo-1578500494198-246f612d3b3d?w=600", CategoryId = c("Vases"), CreatedAt = now.AddDays(-21) },
            new Product { Sku = "VS-CER-01", Name = "Ceramic Bud Vase Set", Description = "Set of 3 minimalist white ceramic bud vases.", Price = 26.00m, Stock = 18, Color = "White", ImageUrl = "https://images.unsplash.com/photo-1602298603431-8d2e89f1abf2?w=600", CategoryId = c("Vases"), CreatedAt = now.AddDays(-17) },

            // Planters
            new Product { Sku = "PL-TER-01", Name = "Terracotta Planter Medium", Description = "Classic 20cm terracotta planter with drainage.", Price = 12.00m, Stock = 40, Color = "Terracotta", ImageUrl = "https://images.unsplash.com/photo-1485955900006-10f4d324d411?w=600", CategoryId = c("Planters"), CreatedAt = now.AddDays(-16) },
            new Product { Sku = "PL-CER-01", Name = "Modern Ceramic Planter", Description = "Matte white ceramic planter, fits 6-inch pots.", Price = 22.00m, Stock = 22, Color = "White", ImageUrl = "https://images.unsplash.com/photo-1485955900006-10f4d324d411?w=600", CategoryId = c("Planters"), CreatedAt = now.AddDays(-19) },

            // Tools
            new Product { Sku = "TL-PRN-01", Name = "Pruning Shears", Description = "Bypass pruning shears with ergonomic grip. Carbon steel.", Price = 19.99m, Stock = 25, Color = "Red", ImageUrl = "https://images.unsplash.com/photo-1542354338-7ae0a82f6c91?w=600", CategoryId = c("Tools"), CreatedAt = now.AddDays(-24) },
            new Product { Sku = "TL-WAT-01", Name = "Brass Watering Can", Description = "1.5L brass watering can with a long spout — perfect for indoor plants.", Price = 34.00m, Stock = 15, Color = "Brass", ImageUrl = "https://jennacooperla.com/cdn/shop/files/kikkerland-garden-tools-objects-watering-can-43985631019263.jpg?v=1727956952", CategoryId = c("Tools"), IsFeatured = true, CreatedAt = now.AddDays(-26) },
            new Product { Sku = "TL-GLV-01", Name = "Gardening Gloves", Description = "Breathable nitrile-coated gloves, sizes M/L.", Price = 8.50m, Stock = 50, Color = "Green", ImageUrl = "https://cdn11.bigcommerce.com/s-fs1e9gadbj/images/stencil/1280x1280/products/143/502/Sun_gloves___28654.1726160673.jpg?c=1", CategoryId = c("Tools"), CreatedAt = now.AddDays(-15) },

            // Accessories
            new Product { Sku = "AC-RIB-01", Name = "Satin Ribbon Roll", Description = "Premium satin ribbon, 10m roll. Available in multiple colors.", Price = 6.00m, Stock = 80, Color = "Pink", ImageUrl = "https://images.unsplash.com/photo-1607344645866-009c320b63e0?w=600", CategoryId = c("Accessories"), CreatedAt = now.AddDays(-27) },
            new Product { Sku = "AC-FOD-01", Name = "Plant Food Universal", Description = "Liquid fertilizer for all flowering plants — 500ml.", Price = 9.99m, Stock = 60, Color = "Green", ImageUrl = "https://images.unsplash.com/photo-1466692476868-aef1dfb1e735?w=600", CategoryId = c("Accessories"), CreatedAt = now.AddDays(-23) },
            new Product { Sku = "AC-GFT-01", Name = "Gift Wrap Set", Description = "Decorative kraft paper + ribbon + tag for hand-wrapping bouquets.", Price = 11.50m, Stock = 35, Color = "Brown", ImageUrl = "https://images.unsplash.com/photo-1513201099705-a9746e1e201f?w=600", CategoryId = c("Accessories"), CreatedAt = now.AddDays(-4) }
        );
        db.SaveChanges();
    }

    private static void SeedDiscounts(AppDbContext db)
    {
        if (db.DiscountCodes.Any()) return;

        db.DiscountCodes.AddRange(
            new DiscountCode { Code = "WELCOME10", Percentage = 10, MinOrderTotal = 0, IsActive = true, MaxUses = 0 },
            new DiscountCode { Code = "BLOOM20", Percentage = 20, MinOrderTotal = 50, IsActive = true, ExpiresAt = DateTime.UtcNow.AddMonths(3), MaxUses = 100 },
            new DiscountCode { Code = "VIP30", Percentage = 30, MinOrderTotal = 100, IsActive = true, MaxUses = 50 }
        );
        db.SaveChanges();
    }

    private static void SeedReviews(AppDbContext db)
    {
        if (db.Reviews.Any()) return;

        var anna = db.Users.FirstOrDefault(u => u.Email == "anna@example.com");
        var bob = db.Users.FirstOrDefault(u => u.Email == "bob@example.com");
        if (anna is null || bob is null) return;

        var redRose = db.Products.FirstOrDefault(p => p.Sku == "RO-RED-01");
        var orchid = db.Products.FirstOrDefault(p => p.Sku == "OR-PUR-01");
        var bouquet = db.Products.FirstOrDefault(p => p.Sku == "BQ-ROM-01");
        var wateringCan = db.Products.FirstOrDefault(p => p.Sku == "TL-WAT-01");

        if (redRose is not null)
        {
            db.Reviews.Add(new Review { ProductId = redRose.Id, UserId = anna.Id, Rating = 5, Comment = "Absolutely stunning! Arrived perfectly fresh.", CreatedAt = DateTime.UtcNow.AddDays(-3) });
            db.Reviews.Add(new Review { ProductId = redRose.Id, UserId = bob.Id, Rating = 4, Comment = "Beautiful color, but a few wilted petals.", CreatedAt = DateTime.UtcNow.AddDays(-1) });
        }
        if (orchid is not null)
            db.Reviews.Add(new Review { ProductId = orchid.Id, UserId = anna.Id, Rating = 5, Comment = "Already blooming for 6 weeks. Outstanding.", CreatedAt = DateTime.UtcNow.AddDays(-10) });
        if (bouquet is not null)
            db.Reviews.Add(new Review { ProductId = bouquet.Id, UserId = bob.Id, Rating = 5, Comment = "Gifted to my partner — she loved it!", CreatedAt = DateTime.UtcNow.AddDays(-5) });
        if (wateringCan is not null)
            db.Reviews.Add(new Review { ProductId = wateringCan.Id, UserId = anna.Id, Rating = 4, Comment = "Looks gorgeous. A bit heavy when full.", CreatedAt = DateTime.UtcNow.AddDays(-7) });

        db.SaveChanges();
    }
}
