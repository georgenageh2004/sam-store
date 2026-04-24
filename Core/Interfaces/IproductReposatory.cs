using System;
// using System.Collections.Generic;
// using System.Threading.Tasks;
using Core.Entities;

namespace Core.Interfaces;

public interface IproductReposatory
{
    Task<IReadOnlyList<Product>> GetProductsAsync(string? Type , string? sort);
    Task<Product> GetProductByIdAsync(int id);
    Task<IReadOnlyList<string>> GetTypesAsync();
    Task<Product> CreateProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(Product product);
    bool productExists(int id);
    Task<bool> SaveAllAsync();


}
