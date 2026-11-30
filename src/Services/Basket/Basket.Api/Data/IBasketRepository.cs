namespace Basket.Api.Data;

public interface IBasketRepository
{
    Task<ShoppingCart> GetBasket(string userName);
    Task<string> StoreBasket(ShoppingCart basket);
    Task<bool> UpdateBasket(string userName,ShoppingCartItem item);
    Task<bool> DeleteBasket(string userName);
    Task<IEnumerable<ShoppingCart>> GetAllBaskets();
}
