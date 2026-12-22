namespace AuraWealth.MarketData.Contracts
{
    public sealed record TradableQuoteResult(
    bool IsTradable,
    string Symbol,
    decimal? Price,
    string? CurrencyCode,
    DateTime? ObservedAtUtc,
    QuoteRejectionReason? RejectionReason = null)
    {
        public static TradableQuoteResult Tradable(
            string symbol,
            decimal price,
            string currencyCode,
            DateTime observedAtUtc) =>
            new(true, symbol, price, currencyCode, observedAtUtc);

        public static TradableQuoteResult Rejected(
            string symbol,
            QuoteRejectionReason reason) =>
            new(false, symbol, null, null, null, reason);
    }
}
