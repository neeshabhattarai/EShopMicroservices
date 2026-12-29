using RabbitMQ.Client;
using Microsoft.Extensions.Hosting;

namespace Ordering.Infastructure.Messaging;

public static class RabbitMQConnectionProvider
{
    public static async  Task<IConnection> CreateAsync()
    {
        var factory = new ConnectionFactory(){
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest",
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
            ConsumerDispatchConcurrency=5
        };
        return await factory.CreateConnectionAsync();
    }
    
}
