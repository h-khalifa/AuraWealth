namespace AuraWealth.MarketData.Contracts
{
    public interface IMarketDataProvider
    {
        Task<TradableQuoteResult> GetTradableQuoteAsync(
        string symbol,
        CancellationToken cancellationToken = default);
    }
}
