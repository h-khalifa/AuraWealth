namespace AuraWealth.MarketData.Contracts
{
    public enum QuoteRejectionReason
    {
        InstrumentNotFound = 1,
        InstrumentSuspended = 2,
        InstrumentDelisted = 3,
        NoQuoteAvailable = 4,
        StaleQuote = 5
    }
}
