
using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.Api.Data;

public class CachedBasketRepository(IBasketRepository basketRepository,IDistributedCache distributedCache) : IBasketRepository
{
    public async Task<bool> DeleteBasket(string userName)
    {
        await basketRepository.DeleteBasket(userName);
        await distributedCache.RemoveAsync(userName);
        return true;
    }

    public async Task<IEnumerable<ShoppingCart>> GetAllBaskets()
    {
        var baskets = await distributedCache.GetStringAsync("baskets");
        if (baskets is not null)
        {
            return JsonSerializer.Deserialize<IEnumerable<ShoppingCart>>(baskets)!;
        }
         var totalBaskets = await basketRepository.GetAllBaskets();
         await distributedCache.SetStringAsync("baskets",JsonSerializer.Serialize(totalBaskets));
         return totalBaskets;
    }

    public async Task<ShoppingCart> GetBasket(string userName)
    {
        var cachedBasket = await distributedCache.GetStringAsync(userName);
        if (cachedBasket is not null)
        {
            return JsonSerializer.Deserialize<ShoppingCart>(cachedBasket)!;
        }
        var basket = await basketRepository.GetBasket(userName);
        if (basket is  null)
        {
            throw new NotFoundException(typeof(ShoppingCart).Name,userName);
        }
        return basket;
    }

    public async Task<string> StoreBasket(ShoppingCart basket)
    {
        await basketRepository.StoreBasket(basket);
        await distributedCache.SetStringAsync(basket.UserName,JsonSerializer.Serialize(basket));
        return basket.UserName;
    }

    public async Task<bool> UpdateBasket(string userName, ShoppingCartItem item)
    {
       var cachedBasket = await distributedCache.GetStringAsync(userName);
        if (cachedBasket is not null)
        {
            var basket = JsonSerializer.Deserialize<ShoppingCart>(cachedBasket)!;
            basket.Items[0].Quantity = item.Quantity;
            basket.Items[0].ProductName = item.ProductName;
            basket.Items[0].Price = item.Price;
            basket.Items[0].ImageUrl = item.ImageUrl;
            basket.Items[0].Color = item.Color;
            await distributedCache.SetStringAsync(userName, JsonSerializer.Serialize(basket));
            await basketRepository.UpdateBasket(userName, item);
            return true;
        }
        return await basketRepository.UpdateBasket(userName,item);
    }
}
