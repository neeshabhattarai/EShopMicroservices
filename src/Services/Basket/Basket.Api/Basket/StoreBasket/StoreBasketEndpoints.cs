namespace Basket.Api.Basket.StoreBasket;

public record StoreBasketRequest(ShoppingCart Basket);
public record StoreBasketResponse(string UserName);
public class StoreBasketEndpoints:ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/basket", async ([FromBody]StoreBasketRequest request, ISender sender) =>
        {
            var result=await sender.Send(request.Adapt<StoreBasketCommand>());
            return Results.Ok(result.Adapt<StoreBasketResponse>());
        }).WithName("StoreBasket").WithTags("Basket");
    }
    
}
