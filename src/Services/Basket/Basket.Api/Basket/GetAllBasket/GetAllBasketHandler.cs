using BuildingBlocks.CQRS;

namespace Basket.Api.Basket.GetBasket;

public record GetAllBasketsQuery() : IQuery<GetAllBasketsResult>;
public record GetAllBasketsResult(IEnumerable<ShoppingCart> Baskets);
public class GetAllBasketsHandler(IBasketRepository basketRepository) : IQueryHandler<GetAllBasketsQuery, GetAllBasketsResult>
{
    public async Task<GetAllBasketsResult> Handle(GetAllBasketsQuery request, CancellationToken cancellationToken)
    {
        var baskets = await basketRepository.GetAllBaskets();
        return new GetAllBasketsResult(baskets);
    }
}
