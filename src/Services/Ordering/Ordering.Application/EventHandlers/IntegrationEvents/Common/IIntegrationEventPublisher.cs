namespace Ordering.Application.EventHandlers.IntegrationEvents.Common;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken) where T : class;
}
