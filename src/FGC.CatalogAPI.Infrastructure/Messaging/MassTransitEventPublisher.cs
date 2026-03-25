using FGC.CatalogAPI.Application.Abstractions;
using FGC.IntegrationEvents;
using MassTransit;

namespace FGC.CatalogAPI.Infrastructure.Messaging;

public class MassTransitEventPublisher : IIntegrationEventPublisher
{
    private const string OrderPlacedUrn = "urn:message:FGC.IntegrationEvents:OrderPlacedEvent";
    private const string PaymentProcessedUrn = "urn:message:FGC.IntegrationEvents:PaymentProcessedEvent";

    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken) where T : class
    {
        var messageTypeUrn = integrationEvent switch
        {
            OrderPlacedEvent => OrderPlacedUrn,
            PaymentProcessedEvent => PaymentProcessedUrn,
            _ => MessageUrn.ForTypeString(typeof(T))
        };

        return _publishEndpoint.Publish((object)integrationEvent, context =>
        {
            context.Headers.Set(MessageHeaders.MessageType, messageTypeUrn);
            context.SupportedMessageTypes = new[] { messageTypeUrn };
        }, cancellationToken);
    }
}
