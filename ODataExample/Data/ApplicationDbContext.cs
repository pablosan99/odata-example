using Microsoft.EntityFrameworkCore;
using ODataExample.Models;

namespace ODataExample.Data;

/// <summary>
/// Database context for the OData example application
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed Categories
        modelBuilder.Entity<Category>().HasData(
            new Category
            {
                Id = 1,
                Name = "Electronics",
                Description = "Electronic devices and gadgets"
            },
            new Category
            {
                Id = 2,
                Name = "Books",
                Description = "Physical and digital books"
            },
            new Category
            {
                Id = 3,
                Name = "Clothing",
                Description = "Apparel and fashion items"
            },
            new Category
            {
                Id = 4,
                Name = "Home & Garden",
                Description = "Home improvement and garden supplies"
            },
            new Category
            {
                Id = 5,
                Name = "Sports & Outdoors",
                Description = "Sports equipment and outdoor gear"
            }
        );

        // Seed Products
        var baseDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<Product>().HasData(
            // Electronics
            new Product
            {
                Id = 1,
                Name = "Laptop Pro 15",
                Description = "High-performance laptop with 15-inch display",
                Price = 1299.99m,
                Stock = 25,
                CategoryId = 1,
                CreatedDate = baseDate.AddDays(1)
            },
            new Product
            {
                Id = 2,
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse with long battery life",
                Price = 29.99m,
                Stock = 150,
                CategoryId = 1,
                CreatedDate = baseDate.AddDays(2)
            },
            new Product
            {
                Id = 3,
                Name = "4K Monitor",
                Description = "27-inch 4K UHD monitor",
                Price = 449.99m,
                Stock = 40,
                CategoryId = 1,
                CreatedDate = baseDate.AddDays(3)
            },
            new Product
            {
                Id = 4,
                Name = "Mechanical Keyboard",
                Description = "RGB mechanical gaming keyboard",
                Price = 89.99m,
                Stock = 75,
                CategoryId = 1,
                CreatedDate = baseDate.AddDays(4)
            },
            new Product
            {
                Id = 5,
                Name = "Wireless Headphones",
                Description = "Noise-cancelling Bluetooth headphones",
                Price = 199.99m,
                Stock = 60,
                CategoryId = 1,
                CreatedDate = baseDate.AddDays(5)
            },

            // Books
            new Product
            {
                Id = 6,
                Name = "Clean Code",
                Description = "A handbook of agile software craftsmanship",
                Price = 42.99m,
                Stock = 100,
                CategoryId = 2,
                CreatedDate = baseDate.AddDays(6)
            },
            new Product
            {
                Id = 7,
                Name = "Design Patterns",
                Description = "Elements of reusable object-oriented software",
                Price = 54.99m,
                Stock = 80,
                CategoryId = 2,
                CreatedDate = baseDate.AddDays(7)
            },
            new Product
            {
                Id = 8,
                Name = "The Pragmatic Programmer",
                Description = "Your journey to mastery",
                Price = 39.99m,
                Stock = 90,
                CategoryId = 2,
                CreatedDate = baseDate.AddDays(8)
            },

            // Clothing
            new Product
            {
                Id = 9,
                Name = "Cotton T-Shirt",
                Description = "Comfortable 100% cotton t-shirt",
                Price = 19.99m,
                Stock = 200,
                CategoryId = 3,
                CreatedDate = baseDate.AddDays(9)
            },
            new Product
            {
                Id = 10,
                Name = "Denim Jeans",
                Description = "Classic blue denim jeans",
                Price = 59.99m,
                Stock = 120,
                CategoryId = 3,
                CreatedDate = baseDate.AddDays(10)
            },
            new Product
            {
                Id = 11,
                Name = "Winter Jacket",
                Description = "Warm insulated winter jacket",
                Price = 129.99m,
                Stock = 50,
                CategoryId = 3,
                CreatedDate = baseDate.AddDays(11)
            },

            // Home & Garden
            new Product
            {
                Id = 12,
                Name = "LED Desk Lamp",
                Description = "Adjustable LED desk lamp with USB charging",
                Price = 34.99m,
                Stock = 85,
                CategoryId = 4,
                CreatedDate = baseDate.AddDays(12)
            },
            new Product
            {
                Id = 13,
                Name = "Garden Tool Set",
                Description = "Complete 10-piece garden tool set",
                Price = 79.99m,
                Stock = 45,
                CategoryId = 4,
                CreatedDate = baseDate.AddDays(13)
            },
            new Product
            {
                Id = 14,
                Name = "Indoor Plant Pot",
                Description = "Ceramic plant pot with drainage",
                Price = 24.99m,
                Stock = 110,
                CategoryId = 4,
                CreatedDate = baseDate.AddDays(14)
            },

            // Sports & Outdoors
            new Product
            {
                Id = 15,
                Name = "Yoga Mat",
                Description = "Non-slip exercise yoga mat",
                Price = 29.99m,
                Stock = 95,
                CategoryId = 5,
                CreatedDate = baseDate.AddDays(15)
            },
            new Product
            {
                Id = 16,
                Name = "Camping Tent",
                Description = "4-person waterproof camping tent",
                Price = 159.99m,
                Stock = 30,
                CategoryId = 5,
                CreatedDate = baseDate.AddDays(16)
            },
            new Product
            {
                Id = 17,
                Name = "Running Shoes",
                Description = "Lightweight running shoes with cushioning",
                Price = 89.99m,
                Stock = 75,
                CategoryId = 5,
                CreatedDate = baseDate.AddDays(17)
            },
            new Product
            {
                Id = 18,
                Name = "Water Bottle",
                Description = "Insulated stainless steel water bottle",
                Price = 24.99m,
                Stock = 150,
                CategoryId = 5,
                CreatedDate = baseDate.AddDays(18)
            }
        );
    }
}
