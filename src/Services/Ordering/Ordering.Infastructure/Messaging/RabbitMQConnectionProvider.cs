using RabbitMQ.Client;

namespace Ordering.Infastructure.Messaging;

public static class RabbitMQConnectionProvider
{
    public static async Task<IConnection> CreateAsync()
    {
        var connectionFactory = new ConnectionFactory()
        {
            HostName = "127.0.0.1",
            Port = 5672,
            UserName = "guest",
            Password = "guest",
            RequestedConnectionTimeout=TimeSpan.FromSeconds(10)
        };
        return await connectionFactory.CreateConnectionAsync();
    }
}
