using Microsoft.EntityFrameworkCore;
using Ordering.Domain.Entity;
using Ordering.Domain.Interface;

namespace Ordering.Infastructure.Repository;

public class OrderRepository(OrderDbContext context) : IOrderRepository
{
    public async Task<Guid> AddAsync(Order order)
    {
        await context.Orders.AddAsync(order);
        await context.SaveChangesAsync();
        Console.WriteLine($"Saved Order ID: {order.OrderId}");
        var count = await context.Orders.CountAsync();
        Console.WriteLine($"Total orders: {count}");
        return order.OrderId;
    }
    public async Task<Guid> UpdateAsync(Order order)
    {
        context.Update(order);
        await context.SaveChangesAsync();
        return order.OrderId;
    }
    public async Task<Order> FindById(Guid orderId)
    {
        if (orderId==Guid.Empty)
            throw new ArgumentNullException(orderId.ToString());
        var order = await context.Orders.FirstOrDefaultAsync(x => x.OrderId == orderId);
        if (order == null)
            throw new InvalidOperationException("Order cannot be found");
        return order;
    }
}
