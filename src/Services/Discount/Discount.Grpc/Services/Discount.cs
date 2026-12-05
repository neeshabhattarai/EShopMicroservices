using Grpc.Core;
namespace Discount.Grpc.Services;

public class DiscountService:Discount.Grpc.DiscountService.DiscountServiceBase
{
    public override Task<CuponModels> GetDiscount(GetDiscountRequest request, ServerCallContext context)
    {
        return Task.FromResult(new CuponModels
        {
            Id = 1,
            ProductName = "IPhone X",
            Amount = 100
        });
    }
    public override Task<CuponModels> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        return Task.FromResult(new CuponModels
        {
            Id = 1,
            ProductName = "IPhone X",
            Amount = 100
        });
    }
    public override Task<CuponModels> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        return Task.FromResult(new CuponModels
        {
            Id = 1,
            ProductName = "IPhone X",
            Amount = 100
        });
    }
    public override Task<CuponModels> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
    {
        return Task.FromResult(new CuponModels
        {
            Id = 1,
            ProductName = "IPhone X",
            Amount = 100
        });
    }
}
