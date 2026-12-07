using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OutboxExperiment.ServiceDefaults.Messaging;
using RabbitMQ.Client;

namespace OutboxExperiment.ServiceDefaults.Extensions;

public static class MessagingExtensions
{
    public static async Task AddRabbitMqAsync(this IServiceCollection services, IConfiguration configuration)
    {
        var messagingConnection = configuration.GetConnectionString("Messaging")
            ?? throw new InvalidOperationException("Missing ConnectionStrings:Messaging");

        var factory = new ConnectionFactory { Uri = new Uri(messagingConnection) };
        var connection = await factory.CreateConnectionAsync();

        // Durable queue, so messages survive until they are acked.
        await using (var channel = await connection.CreateChannelAsync())
        {
            await channel.QueueDeclareAsync(Queues.OrderPlaced, durable: true, exclusive: false, autoDelete: false);
        }

        services.AddSingleton(connection);
    }
}
