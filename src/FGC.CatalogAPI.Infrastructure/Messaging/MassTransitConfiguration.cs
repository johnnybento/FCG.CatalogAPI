using FGC.IntegrationEvents;
using MassTransit;
using Microsoft.Extensions.Configuration;

namespace FGC.CatalogAPI.Infrastructure.Messaging;

public static class MassTransitConfiguration
{
    public static void ConfigureRabbitMq(
        IRabbitMqBusFactoryConfigurator cfg,
        IBusRegistrationContext context,
        IConfiguration configuration)
    {
        var host = configuration["RabbitMQ:Host"] ?? "localhost";
        var user = configuration["RabbitMQ:Username"] ?? "guest";
        var password = configuration["RabbitMQ:Password"] ?? "guest";
        var vhost = configuration["RabbitMQ:VirtualHost"] ?? "/";
        var orderPlacedEntityName = configuration["RabbitMQ:OrderPlacedEntityName"] ?? "order-placed";
        var paymentProcessedEntityName = configuration["RabbitMQ:PaymentProcessedEntityName"] ?? "payment-processed";
        var paymentProcessedQueue = configuration["RabbitMQ:PaymentProcessedQueue"] ?? "payment-processed-queue";

        cfg.Host(host, vhost, h =>
        {
            h.Username(user);
            h.Password(password);
        });

        cfg.Message<OrderPlacedEvent>(x => x.SetEntityName(orderPlacedEntityName));
        cfg.Message<PaymentProcessedEvent>(x => x.SetEntityName(paymentProcessedEntityName));

        cfg.ReceiveEndpoint(paymentProcessedQueue, e =>
        {
            e.ConfigureConsumer<PaymentProcessedConsumer>(context);
        });
    }
}
