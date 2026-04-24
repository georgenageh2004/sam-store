using System;
using Core.Entities;

namespace Core.Interfaces;

public interface ICartService
{
Task<Shopping_cart?> GetCartAsync(string key);
Task<Shopping_cart?> SetCartAsync(Shopping_cart cart);
Task<bool> DeleteCartAsync(string key);

}
