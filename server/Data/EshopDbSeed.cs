using server.Models;

namespace server.Data;

public static class EshopDbSeed
{
    public static void Initialize(EshopDbContext context)
    {
        if (context.Products.Any())
        {
            return;
        }

        var products = new List<Product>
        {
            new Product
            {
                Name = "Classic Leather Tote",
                Description = "Premium leather tote bag with room for your laptop, wallet, and everyday essentials.",
                Category = "Bags",
                Price = 129.99m,
                ImageUrl = "https://images.unsplash.com/photo-1512436991641-6745cdb1723f?auto=format&fit=crop&w=900&q=80",
                Rating = 4.7,
                Stock = 18,
            },
            new Product
            {
                Name = "Wireless Noise-Cancelling Headphones",
                Description = "Comfortable wireless headphones with active noise cancellation and long battery life.",
                Category = "Electronics",
                Price = 199.99m,
                ImageUrl = "https://images.unsplash.com/photo-1512314889357-e157c22f938d?auto=format&fit=crop&w=900&q=80",
                Rating = 4.8,
                Stock = 26,
            },
            new Product
            {
                Name = "Smart Fitness Watch",
                Description = "Track workouts, sleep, and notifications with a sleek smartwatch designed for every day.",
                Category = "Wearables",
                Price = 159.99m,
                ImageUrl = "https://images.unsplash.com/photo-1516574187841-cb9cc2ca948b?auto=format&fit=crop&w=900&q=80",
                Rating = 4.5,
                Stock = 34,
            },
            new Product
            {
                Name = "Organic Cotton Tee Pack",
                Description = "Comfortable organic cotton tees with a modern fit and soft feel.",
                Category = "Apparel",
                Price = 39.99m,
                ImageUrl = "https://images.unsplash.com/photo-1521334884684-d80222895322?auto=format&fit=crop&w=900&q=80",
                Rating = 4.6,
                Stock = 50,
            },
        };

        context.Products.AddRange(products);
        context.SaveChanges();
    }
}
