using Ordering.Domain.Entity;
namespace Ordering.Domain.Interface;

public interface IOrderRepository
{
    Task<Guid> AddAsync(Order order);
}
