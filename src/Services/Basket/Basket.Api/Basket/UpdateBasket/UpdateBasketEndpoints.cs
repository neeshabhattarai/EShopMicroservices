
namespace Basket.Api.Basket.UpdateBasket;

public record UpdateBasketRequest(ShoppingCartItem Item); 
public class UpdateBasketEndpoints (): ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/basket/{userName}", async ([FromRoute]string userName, [FromBody]UpdateBasketRequest item, ISender sender) =>
        {
            var command = new UpdateBasketCommand(userName, item.Item);
            var response=await sender.Send(command);
            return Results.Ok(response.IsUpdated);
        }).WithName("UpdateBasket").WithTags("Basket");
    }
}
