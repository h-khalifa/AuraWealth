using AuraWealth.MarketData.Application.Common.Interfaces;
using AuraWealth.MarketData.Application.Common.Models;
using AuraWealth.MarketData.Contracts.Events;
using AuraWealth.MarketData.Domain.TradableAssets.Events;
using MediatR;

namespace AuraWealth.MarketData.Application.TradableAssets.EventHandlers;

public sealed class PriceUpdatedDomainEventHandler(
    IPriceTickRepository priceTickRepository, IPublisher publisher) : INotificationHandler<PriceUpdatedDomainEvent>
{
    public async Task Handle(PriceUpdatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var integrationEvent = new InstrumentPriceUpdatedIntegrationEvent(
            Guid.NewGuid(),
            notification.InstrumentId,
            notification.Symbol,
            notification.PreviousPrice,
            notification.NewPrice,
            notification.CurrencyCode,
            notification.ObservedAtUtc);

        var tick = new PriceTick
        {
            Id = Guid.NewGuid(),
            InstrumentId = notification.InstrumentId,
            Symbol = notification.Symbol,
            Price = notification.NewPrice,
            CurrencyCode = notification.CurrencyCode,
            ObservedAtUtc = notification.ObservedAtUtc
        };

        await publisher.Publish(integrationEvent, cancellationToken);
        await priceTickRepository.AddAsync(tick, cancellationToken);
    }
}