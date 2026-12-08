using AuraWealth.BuildingBlocks.Application.Interfaces;
using AuraWealth.BuildingBlocks.Domain;
using AuraWealth.MarketData.Contracts;
using AuraWealth.PortfolioTrading.Domain.Common;
using AuraWealth.PortfolioTrading.Domain.TraderProfiles;
using MediatR;

namespace AuraWealth.PortfolioTrading.Application.TraderProfiles.Commands.BuyAsset
{
    public class BuyAssetCommandHandler : IRequestHandler<BuyAssetCommand>
    {
        private readonly IDomainRepository<TraderProfile> _traderProfileRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMarketDataProvider _marketDataProvider;

        public BuyAssetCommandHandler(IDomainRepository<TraderProfile> traderProfileRepository, IUnitOfWork unitOfWork, IMarketDataProvider marketDataProvider)
        {
            _traderProfileRepository = traderProfileRepository;
            _unitOfWork = unitOfWork;
            _marketDataProvider = marketDataProvider;
        }
        public async Task Handle(BuyAssetCommand request, CancellationToken cancellationToken)
        {
            //load the trader profile
            var traderProfile = await _traderProfileRepository.GetByIdAsync(request.TraderId, cancellationToken);
            if (traderProfile == null) 
                throw new KeyNotFoundException();

            //fetch the current unit price from the market data provider
            var quoteResult = await _marketDataProvider.GetTradableQuoteAsync(request.TickerSymbol, cancellationToken);
            //if(!quoteResult.IsTradable)
            //{
            //    var ex = quoteResult.RejectionReason switch
            //    {
            //        QuoteRejectionReason.InstrumentDelisted => new InvalidOperationException($"The ticker symbol '{request.TickerSymbol}' is delisted and cannot be traded."),
            //        QuoteRejectionReason.InstrumentNotFound => new InvalidOperationException($"The ticker symbol '{request.TickerSymbol}' was not found."),
            //        QuoteRejectionReason.InstrumentSuspended => new InvalidOperationException($"The ticker symbol '{request.TickerSymbol}' is currently suspended and cannot be traded."),
            //        QuoteRejectionReason.NoQuoteAvailable => new InvalidOperationException($"No quote is available for the ticker symbol '{request.TickerSymbol}' at this time."),
            //        QuoteRejectionReason.StaleQuote => new InvalidOperationException($"The quote for the ticker symbol '{request.TickerSymbol}' is stale and cannot be used for trading."),
            //        _ => new InvalidOperationException($"The ticker symbol '{request.TickerSymbol}' is not tradable for an unknown reason.")
            //    };
            //    throw ex;
            //}
            if (!quoteResult.IsTradable)
                throw new InvalidOperationException("Asset is not tradable. current state: " + quoteResult?.RejectionReason.ToString());

            //perform the buy asset operation
            traderProfile.BuyAsset(new TickerSymbol(request.TickerSymbol), request.Quantity, new Money(quoteResult.Price ?? 0));

            //save changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
