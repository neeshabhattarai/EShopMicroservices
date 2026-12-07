namespace Basket.Api.Basket.StoreBasket;
public record StoreBasketCommand(ShoppingCart Basket) : ICommand<StoreBasketResult>;
public record StoreBasketResult(string UserName);
public class StoreBasketValidator:AbstractValidator<StoreBasketCommand>
{
    public StoreBasketValidator()
    {
        RuleFor(x => x.Basket.UserName).NotEmpty().WithMessage("UserName is required");
        RuleForEach(x => x.Basket.Items).SetValidator(new ShoppingCartItemValidator());
    }
}
public class ShoppingCartItemValidator:AbstractValidator<ShoppingCartItem>
{
    public ShoppingCartItemValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("ProductId is required");
        RuleFor(x => x.ProductName).NotEmpty().WithMessage("ProductName is required");
        RuleFor(x => x.Quantity).NotEmpty().WithMessage("Quantity is required");
        RuleFor(x => x.Price).NotEmpty().WithMessage("Price is required");
        RuleFor(x => x.Color).NotEmpty().WithMessage("Color is required");
        RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("ImageUrl is required");
    }
}
public class StoreBasketHandler(IBasketRepository basketRepository,DiscountProtoService.DiscountProtoServiceClient discountProto) : ICommandHandler<StoreBasketCommand, StoreBasketResult>
{
    public async Task<StoreBasketResult> Handle(StoreBasketCommand request, CancellationToken cancellationToken)
    {
        GetDiscounts(request.Basket);
        var result = await basketRepository.StoreBasket(request.Basket);
        return new StoreBasketResult(result);
    }
    public async void GetDiscounts(ShoppingCart basket)
    {
        foreach (var item in basket.Items)
        {
            var discount = await discountProto.GetDiscountAsync(new GetDiscountRequest { ProductName = item.ProductName });
            item.Price -= (decimal) discount.Amount;
        }
    }
}

