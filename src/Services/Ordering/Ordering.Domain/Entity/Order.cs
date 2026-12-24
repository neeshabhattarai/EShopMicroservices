using Ordering.Domain.Enum;
using Ordering.Domain.Event;
using Ordering.Domain.Interface;
using Ordering.Domain.ValueObjects;
namespace Ordering.Domain.Entity;

public class Order
{
    public Guid OrderId { get; private set; }
    
    public Guid CustomerId { get; private set; }
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private Order()
    {
        
    }

    public Order(Guid customerId,ShippingAddress address)
    {
        if (customerId == Guid.Empty)
            throw new ArgumentException("Customer Id cannot be empty");
        if (address == null)
            ArgumentNullException.ThrowIfNull(address);
        this.CustomerId = customerId;
        this.OrderId = Guid.NewGuid();
        this.Address = address;
    }

    public void AddItem(OrderItem item)
    {
        if (OrderStatus == OrderStatus.Cancelled)
            throw new InvalidOperationException("Cannot modify cancelled order");
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        _items.Add(item);
    }

    public void RemoveItem(Guid orderItemId)
    {
        if (OrderStatus == OrderStatus.Cancelled)
            throw new InvalidOperationException("Cannot modify cancelled order");
        var item = _items.FirstOrDefault((val) => val.Id == orderItemId);
        if (item == null)
        {
            throw new InvalidOperationException("Order Item not found");
        }
        _items.Remove(item);
    }

    public void CancelOrder()
    {
        if (OrderStatus == OrderStatus.Cancelled)
            throw new InvalidOperationException("Order is already cancelled.");
        this.OrderStatus = OrderStatus.Cancelled;
        var cancelledEvent = new OrderCancelledEvent(OrderId);
        _domainEvents.Add(cancelledEvent);
    }

    public void UpdateOrderItemQuantity(Guid orderItemId, int quantity)
    {
        if (OrderStatus == OrderStatus.Cancelled)
            throw new InvalidOperationException("Cannot modify cancelled order");
        var item = _items.FirstOrDefault(val => val.Id == orderItemId);
        if (item == null)
        {
            throw new InvalidOperationException("Order Not Found");
        }
        item.UpdateQuantity(quantity);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    public void RaiseOrderCreatedDomainEvent()
    {
        var orderEvent = new OrderCreatedEvent(CustomerId, OrderId, TotalPrice);
        _domainEvents.Add(orderEvent);
    }
    public void ConfirmOrder()
    {
        if (OrderStatus != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be confirmed.");

        if (_items.Count==0)
            throw new InvalidOperationException("Cannot confirm an empty order.");
        OrderStatus = OrderStatus.Confirmed;
        _domainEvents.Add(new OrderConfirmedEvent(OrderId,CustomerId,TotalPrice));

    }

    public decimal TotalPrice => _items.Sum(x => x.SubTotal);
    public OrderStatus OrderStatus { get; private set; } = OrderStatus.Pending;
    public DateTime OrderDate { get; private set; } = DateTime.UtcNow;

    public ShippingAddress Address { get; private set; } = default!;
}
