using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Data;

public class StoreContextSeed
{
    // DTO class for JSON deserialization
    private class ProductDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int QuantityInStock { get; set; }
    }

    public static async Task SeedAsync(storeContext context)
    {
        if (!context.Products.Any())
        {
            // Navigate from API/bin/Debug/net9.0 up to Sam folder, then to Infrastructure
            var path = Path.Combine(Directory.GetParent(AppContext.BaseDirectory)?.Parent?.Parent?.Parent?.Parent?.FullName, 
                        "Infrastructure", "Data", "DataSeed", "products.json");

            var productsData = await File.ReadAllTextAsync(path);

            var productDtos = JsonSerializer.Deserialize<List<ProductDto>>(productsData);
            if (productDtos == null || !productDtos.Any()) return;

            // Convert DTOs to Product entities
            var products = productDtos.Select(dto => new Core.Entities.Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Description = dto.Description,
                PictureUrl = dto.PictureUrl,
                Type = dto.Type,
                QuantityInStock = dto.QuantityInStock
            }).ToList();

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }
    }
}