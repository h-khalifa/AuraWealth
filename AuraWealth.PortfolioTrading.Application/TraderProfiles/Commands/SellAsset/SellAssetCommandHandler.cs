using AuraWealth.BuildingBlocks.Application.Interfaces;
using AuraWealth.BuildingBlocks.Domain;
using AuraWealth.MarketData.Contracts;
using AuraWealth.PortfolioTrading.Domain.Common;
using AuraWealth.PortfolioTrading.Domain.TraderProfiles;
using MediatR;

namespace AuraWealth.PortfolioTrading.Application.TraderProfiles.Commands.SellAsset
{
    public class SellAssetCommandHandler : IRequestHandler<SellAssetCommand>
    {
        private readonly IDomainRepository<TraderProfile> _traderProfileRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMarketDataProvider _marketDataProvider;

        public SellAssetCommandHandler(IDomainRepository<TraderProfile> traderProfileRepository, IUnitOfWork unitOfWork, IMarketDataProvider marketDataProvider)
        {
            _traderProfileRepository = traderProfileRepository;
            _unitOfWork = unitOfWork;
            _marketDataProvider = marketDataProvider;
        }
        public async Task Handle(SellAssetCommand request, CancellationToken cancellationToken)
        {
            //load the trader profile
            var traderProfile = await _traderProfileRepository.GetByIdAsync(request.TraderId, cancellationToken);
            if (traderProfile == null)
                throw new KeyNotFoundException();

            //fetch the current unit price from the market data provider
            var quoteResult = await _marketDataProvider.GetTradableQuoteAsync(request.TickerSymbol, cancellationToken);
            if (!quoteResult.IsTradable)
                throw new InvalidOperationException("Asset is not tradable. current state: " + quoteResult?.RejectionReason.ToString());

            //execute the sell asset operation
            traderProfile.SellAsset(new TickerSymbol(request.TickerSymbol), request.Quantity, new Money(quoteResult?.Price ?? 0));

            //persist the changes
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
