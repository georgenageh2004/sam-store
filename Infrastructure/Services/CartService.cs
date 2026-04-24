using System;
using System.Text.Json;
using Core.Entities;
using Core.Interfaces;
using StackExchange.Redis;

namespace Infrastructure.Services;

public class CartService(IConnectionMultiplexer redis): ICartService
{
    private readonly IDatabase _database=redis.GetDatabase();
    public async Task<bool> DeleteCartAsync(string key)
    {
        return await _database.KeyDeleteAsync(key);
    }

    public async Task<Shopping_cart?> GetCartAsync(string key)
    {
       var data= await _database.StringGetAsync(key);
       return data.IsNullOrEmpty ? null : JsonSerializer.Deserialize<Shopping_cart>(data);
    }

    public async Task<Shopping_cart?> SetCartAsync(Shopping_cart cart)
    {
       var created=await _database.StringSetAsync(cart.Id,
       JsonSerializer.Serialize(cart),TimeSpan.FromDays(30));
       
       if (!created) return null;
       return await GetCartAsync(cart.Id);
    }
}
