
using Basket.Api.Exception;

namespace Basket.Api.Data;

public class BasketRepository(IDocumentSession documentSession) : IBasketRepository
{
    public async Task<bool> DeleteBasket(string userName)
    {
        documentSession.Delete<ShoppingCart>(userName);
        await documentSession.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ShoppingCart>> GetAllBaskets()
    {
        return await documentSession.Query<ShoppingCart>().ToListAsync();
    }

    public async Task<ShoppingCart> GetBasket(string userName)
    {
        var basket = await documentSession.LoadAsync<ShoppingCart>(userName);
        return basket ?? throw new BasketNotFoundException(typeof(ShoppingCart).Name, userName);
    }

    public async Task<string> StoreBasket(ShoppingCart basket)
    {
        documentSession.Store(basket);
        await documentSession.SaveChangesAsync();
        return basket.UserName;
    }

    public async Task<bool> UpdateBasket(string userName,ShoppingCartItem item)
    {
        var basket = await GetBasket(userName);
        var existingItem = basket.Items.FirstOrDefault(x => x.ProductId == item.ProductId);
        if (existingItem == null)
        {
            throw new BasketNotFoundException("Item not found");
        }
        existingItem.ProductName = item.ProductName;
        existingItem.Quantity = item.Quantity;
        existingItem.Price = item.Price;
        existingItem.Color = item.Color;
        existingItem.ImageUrl = item.ImageUrl;
        documentSession.Store(basket);
        await documentSession.SaveChangesAsync();
        return true;
    }
}
