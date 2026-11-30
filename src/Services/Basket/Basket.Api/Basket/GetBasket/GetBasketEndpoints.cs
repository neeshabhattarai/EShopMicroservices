namespace Basket.Api.Basket.GetBasket;

public record GetBasketResponse(ShoppingCart Basket);
public class GetBasketEndpoints:ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/basket/{userName}", async ([FromRoute]string userName, ISender sender) =>
        {
            var basket = await sender.Send(new GetBasketQuery(userName));
            return Results.Ok(basket.Adapt<GetBasketResponse>());

        }).WithName("GetBasket").WithTags("Basket");
    }
}
