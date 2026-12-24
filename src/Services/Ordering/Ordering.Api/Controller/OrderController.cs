using Carter;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ordering.Application.Order.ConfirmOrder;
using Ordering.Application.Order.CreateOrder;

namespace Ordering.Api.Controller;

public class OrderController : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/createOrder", async (CreateOrderEndpoint endpoint, ISender sender) =>
        {
            var result = await sender.Send(endpoint);
            return Results.Ok(result);
        });

        app.MapGet("/confirm/{orderId}", async([FromRoute] Guid orderId,ISender sender) =>
        {
            var result = await sender.Send(new ConfirmOrderCommand(orderId));
            Results.Ok(result.orderId);
        });

    }
}
