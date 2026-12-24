namespace Ordering.Application.EventHandlers.IntegrationEvents;

public record OrderConfirmedIntegrationEvent(Guid orderId, Guid customerId, decimal totalPrice);
