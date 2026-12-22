using MediatR;

namespace AuraWealth.MarketData.Contracts.Events;

public sealed record InstrumentPriceUpdatedIntegrationEvent(
    Guid EventId,
    Guid InstrumentId,
    string Symbol,
    decimal? PreviousPrice,
    decimal NewPrice,
    string CurrencyCode,
    DateTime ObservedAtUtc) : INotification;