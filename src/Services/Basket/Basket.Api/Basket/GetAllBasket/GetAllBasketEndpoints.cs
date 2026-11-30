
namespace Basket.Api.Basket.GetBasket;

public record GetAllBasketsResponse(IEnumerable<ShoppingCart> Baskets);

public class GetAllBasketEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/basket", async (ISender sender) =>
        {
            var baskets = await sender.Send(new GetAllBasketsQuery());
            return Results.Ok(baskets.Adapt<GetAllBasketsResponse>());

        }).WithName("GetAllBaskets").WithTags("Basket");
    }
}
