using Ordering.Domain.Entity;
using Ordering.Domain.Interface;

namespace Ordering.Infastructure.Repository;

public class OrderRepository(OrderDbContext context) : IOrderRepository
{
    
    public async Task<Guid> AddAsync(Order order)
    {
        await context.Orders.AddAsync(order);
        return order.OrderId;
    }
}
