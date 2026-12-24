namespace Ordering.Application.EventHandlers.IntegrationEvents.Common;

public interface IIntegrationEventPublisher
{
    Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default)where T:class;
}
