using BidService.Models;
using Contracts;
using MassTransit;
using MongoDB.Entities;

namespace BidService.BackgroundJobs
{
    public class CheckAuctionFinished : BackgroundService
    {
        private readonly IServiceProvider _sp;
        private readonly ILogger<CheckAuctionFinished> _logger;

        public CheckAuctionFinished(IServiceProvider sp, ILogger<CheckAuctionFinished> logger)
        {
            _sp = sp;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                await CheckAuctionAsync(stoppingToken);
                await Task.Delay(5000, stoppingToken);
            }
        }

        private async Task CheckAuctionAsync(CancellationToken stoppingToken)
        {
            using var scope = _sp.CreateScope();
            var endpointPublisher = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

            var db = await DB.InitAsync("Bids");
            var finishedAuctions = await db.Find<Auction>()
                                    .Match(a => a.AuctionEnd <= DateTime.UtcNow)
                                    .Match(a => !a.Finished)
                                    .ExecuteAsync();

            _logger.LogInformation("==> Found {count} auctions that have completed", finishedAuctions.Count);
            
            foreach(var auction in finishedAuctions)
            {
                auction.Finished = true;
                await db.SaveAsync(auction);

                var highestBid = await db.Find<Bid>()
                                    .Match(b => b.AuctionId == auction.ID)
                                    .Match(b => b.BidStatus == BidStatus.Accepted)
                                    .Sort(b => b.Descending(b => b.Amount))
                                    .ExecuteFirstAsync();

                await endpointPublisher.Publish(new AuctionFinished
                {
                    AuctionId = auction.ID,
                    Seller = auction.Seller,
                    Winner = highestBid?.Bidder,
                    Amount = highestBid?.Amount,
                    ItemSold = highestBid != null
                }, stoppingToken);
            }
        }
    }
}
