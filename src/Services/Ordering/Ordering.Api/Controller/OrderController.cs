using Carter;
using MediatR;
using Ordering.Application.Order.CreateOrder;

namespace Ordering.Api.Controller;

public class OrderController : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/createOrder", async(CreateOrderEndpoint endpoint,ISender sender) =>
        {
            var result = await sender.Send(endpoint);
            return Results.Ok(result);
        });
    }
}
