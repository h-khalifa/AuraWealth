using AuraWealth.BuildingBlocks.Application.Interfaces;
using AuraWealth.MarketData.Contracts;
using AuraWealth.MarketData.Domain.Services;
using AuraWealth.MarketData.Domain.TradableAssets.Enums;

namespace AuraWealth.MarketData.Application.Services;

public sealed class MarketDataProvider(
    IReadConnection readConnection,
    IMarketSessionService sessionService,
    TimeProvider timeProvider) : IMarketDataProvider
{
    public async Task<TradableQuoteResult> GetTradableQuoteAsync(
        string symbol,
        CancellationToken cancellationToken = default)
    {
        var normalizedSymbol = symbol.Trim().ToUpperInvariant();

        const string sql = """
            SELECT
                "AssetClass",
                "Status",
                "Quote_Price"         AS "Price",
                "Quote_Currency"      AS "CurrencyCode",
                "Quote_ObservedAtUtc" AS "ObservedAtUtc"
            FROM market_data."TradableAssets"
            WHERE "Symbol" = @Symbol;
            """;

        var row = await readConnection.QueryFirstOrDefaultAsync<QuoteRow>(
            sql,
            new { Symbol = normalizedSymbol });

        if (row is null)
            return TradableQuoteResult.Rejected(normalizedSymbol, QuoteRejectionReason.InstrumentNotFound);

        if (row.Status == nameof(ListingStatus.Suspended))
            return TradableQuoteResult.Rejected(normalizedSymbol, QuoteRejectionReason.InstrumentSuspended);

        if (row.Status == nameof(ListingStatus.Delisted))
            return TradableQuoteResult.Rejected(normalizedSymbol, QuoteRejectionReason.InstrumentDelisted);

        if (!row.Price.HasValue || !row.ObservedAtUtc.HasValue || string.IsNullOrWhiteSpace(row.CurrencyCode))
            return TradableQuoteResult.Rejected(normalizedSymbol, QuoteRejectionReason.NoQuoteAvailable);

        var utcNow = timeProvider.GetUtcNow().UtcDateTime;
        var assetClass = Enum.Parse<AssetClass>(row.AssetClass);
        var session = sessionService.GetCurrentSession(utcNow, assetClass);
        var maxAge = sessionService.GetMaxQuoteAge(session);

        var observedUtc = DateTime.SpecifyKind(row.ObservedAtUtc.Value, DateTimeKind.Utc);
        if ((utcNow - observedUtc) > maxAge)
            return TradableQuoteResult.Rejected(normalizedSymbol, QuoteRejectionReason.StaleQuote);

        return TradableQuoteResult.Tradable(
            normalizedSymbol,
            row.Price.Value,
            row.CurrencyCode,
            observedUtc);
    }

    private sealed record QuoteRow(
        string AssetClass,
        string Status,
        decimal? Price,
        string? CurrencyCode,
        DateTime? ObservedAtUtc);
}