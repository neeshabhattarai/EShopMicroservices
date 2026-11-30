namespace Basket.Api.Exception;

public class BasketNotFoundException:NotFoundException
{
    public BasketNotFoundException(string? message) : base(message)
    {
    }

    public BasketNotFoundException(string? message, System.Exception? innerException) : base(message, innerException)
    {
    }

    public BasketNotFoundException() : base()
    {
    }

    public BasketNotFoundException(string key, string id) : base(key, id)
    {
    }
}
