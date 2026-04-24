using System;
using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class ProductReposatory : IproductReposatory
{
    private readonly storeContext context;
    
    public ProductReposatory(storeContext context)
    {
       this.context = context;
    }
    public async Task<Product> CreateProductAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();
        return product;
    }

    public Task DeleteProductAsync(Product product)
    {
        context.Products.Remove(product);
        return context.SaveChangesAsync();
    }

    public async Task<Product> GetProductByIdAsync(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product == null)
        {
            throw new InvalidOperationException($"Product with id {id} not found.");
        }
        return product;
    }

    public async Task<IReadOnlyList<Product>> GetProductsAsync(string? Type, string? sort)
    {
        var query = context.Products.AsQueryable();
        if (!string.IsNullOrEmpty(Type))
        {
            query = query.Where(p => p.Type == Type);
        }

        query = sort switch
        {
            "priceAsc" => query.OrderBy(p => p.Price),
            "priceDesc" => query.OrderByDescending(p => p.Price),
            _ => query.OrderBy(p => p.Id),

        };

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyList<string>> GetTypesAsync()
    {
        return await context.Products.Select(x => x.Type)
        .Distinct().ToListAsync();
    }

    public bool productExists(int id)
    {
        return context.Products.Any(e => e.Id == id);
    }

    public   Task<bool> SaveAllAsync()
    {
        return Task.FromResult(context.SaveChanges() > 0);
    }

    public Task UpdateProductAsync(Product product)
    {
        context.Entry(product).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        return context.SaveChangesAsync();
    }
}
