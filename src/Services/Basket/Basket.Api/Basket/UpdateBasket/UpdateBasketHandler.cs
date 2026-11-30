

namespace Basket.Api.Basket.UpdateBasket;

public record UpdateBasketCommand(string UserName,ShoppingCartItem Item) : ICommand<UpdateBasketResult>;
public record UpdateBasketResult(bool IsUpdated);

public class UpdateBasketItemValidator:AbstractValidator<UpdateBasketCommand>
{
    public UpdateBasketItemValidator()
    {
        RuleFor(x => x.Item.ProductId).NotEmpty().WithMessage("ProductId is required");
        RuleFor(x => x.Item.ProductName).NotEmpty().WithMessage("ProductName is required");
        RuleFor(x => x.Item.Quantity).NotEmpty().WithMessage("Quantity is required");
        RuleFor(x => x.Item.Price).NotEmpty().WithMessage("Price is required");
        RuleFor(x => x.Item.Color).NotEmpty().WithMessage("Color is required");
        RuleFor(x => x.Item.ImageUrl).NotEmpty().WithMessage("ImageUrl is required");
    }
}
public class UpdateBasketHandler(IBasketRepository basketRepository) : ICommandHandler<UpdateBasketCommand, UpdateBasketResult>
{
    public async Task<UpdateBasketResult> Handle(UpdateBasketCommand request, CancellationToken cancellationToken)
    {
        var basket = await basketRepository.GetBasket(request.UserName);
        if (basket == null)
        {
            throw new NotFoundException("Basket not found");
        }

        var updatedItem = await basketRepository.UpdateBasket(request.UserName, request.Item);
        return new UpdateBasketResult(updatedItem);
    }
}
