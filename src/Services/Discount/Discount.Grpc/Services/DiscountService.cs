using Grpc.Core;
using Discount.Grpc.Data;
using Discount.Grpc.Protos;
using Microsoft.EntityFrameworkCore;
using Mapster;
using Discount.Grpc.Models;

namespace Discount.Grpc.Services;

public class DiscountService(DiscountDbContext dbContext,ILogger<DiscountService> logger) : DiscountProtoService.DiscountProtoServiceBase
{
    public override async Task<CuponModels> GetDiscount(GetDiscountRequest request, ServerCallContext context)
    {
        var discount = await dbContext.Discounts.FirstOrDefaultAsync(x => x.ProductName == request.ProductName);
        if (discount == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Discount with ProductName={request.ProductName} not found."));
        }
        return discount.Adapt<CuponModels>();
    }
    public override async Task<CreateDiscountResponse> CreateDiscount(CreateDiscountRequest request, ServerCallContext context)
    {
        var discount = request.Cupon.Adapt<Cupon>();
        dbContext.Discounts.Add(discount);
        await dbContext.SaveChangesAsync();
        return new CreateDiscountResponse { Cupon = discount.Adapt<CuponModels>() };
    }
    public override async Task<CuponModels> UpdateDiscount(UpdateDiscountRequest request, ServerCallContext context)
    {
        var discount = await dbContext.Discounts.FirstOrDefaultAsync(x => x.ProductName == request.ProductName);
        if (discount == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Discount with ProductName={request.ProductName} not found."));
        }
        discount.Amount = request.Amount;
        discount.Description = request.Description;
        await dbContext.SaveChangesAsync();
        return discount.Adapt<CuponModels>();
    }
    public override async Task<DeleteDiscountResponse> DeleteDiscount(DeleteDiscountRequest request, ServerCallContext context)
    {
        var discount = await dbContext.Discounts.FirstOrDefaultAsync(x => x.ProductName == request.ProductName);
        if (discount == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Discount with ProductName={request.ProductName} not found."));
        }
        dbContext.Discounts.Remove(discount);
        await dbContext.SaveChangesAsync();
        return new DeleteDiscountResponse { Success = true };
    }
}
