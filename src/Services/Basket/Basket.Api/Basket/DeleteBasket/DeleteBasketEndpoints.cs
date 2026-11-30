
namespace Basket.Api.Basket.DeleteBasket;

public class DeleteBasketEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/basket/{userName}", async ([FromRoute]string userName, ISender sender) =>
        {
            await sender.Send(new DeleteBasketCommand(userName));
            return Results.NoContent();
        }).WithName("DeleteBasket").WithTags("Basket");
    }
}
