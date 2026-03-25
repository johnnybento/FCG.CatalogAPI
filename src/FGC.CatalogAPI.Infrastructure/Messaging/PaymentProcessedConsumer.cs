using FGC.IntegrationEvents;
using FGC.CatalogAPI.Domain.Entities;
using FGC.CatalogAPI.Domain.Repositories;
using MassTransit;

namespace FGC.CatalogAPI.Infrastructure.Messaging;

public class PaymentProcessedConsumer : IConsumer<PaymentProcessedEvent>
{
    private readonly IUserGameLibraryRepository _library;
    private readonly IGameRepository _games;

    public PaymentProcessedConsumer(IUserGameLibraryRepository library, IGameRepository games)
    {
        _library = library;
        _games = games;
    }

    public async Task Consume(ConsumeContext<PaymentProcessedEvent> context)
    {
        var message = context.Message;
        if (!message.Approved)
            return;

        if (await _library.ExistsAsync(message.UserId, message.GameId, context.CancellationToken))
            return;

        var game = await _games.GetByIdAsync(message.GameId);
        if (game is null)
            return;

        var entry = UserGameLibrary.Create(message.UserId, message.GameId, DateTime.UtcNow);
        await _library.AddAsync(entry, context.CancellationToken);
    }
}
