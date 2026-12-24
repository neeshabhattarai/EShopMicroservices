using Ordering.Domain.Entity;
namespace Ordering.Domain.Interface;

public interface IOrderRepository
{
    Task<Guid> AddAsync(Order order);
    Task<Guid> UpdateAsync(Order order);
    Task<Order> FindById(Guid orderId);
}
