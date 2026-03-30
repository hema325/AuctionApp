using AuctionService.Data;
using Contracts;
using MassTransit;

namespace AuctionService.Consumers
{
    public class BidPlacedConsumer : IConsumer<BidPlaced>
    {
        private readonly AppDbContext _dbContext;

        public BidPlacedConsumer(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }



        public async Task Consume(ConsumeContext<BidPlaced> context)
        {
            var message = context.Message;
            var auction = await _dbContext.Auctions.FindAsync(Guid.Parse(message.AuctionId));

            if(auction.CurrenthighBid == null || 
                auction.CurrenthighBid < message.Amount &&
                message.BidStatus.Contains("Accepted"))
            {
                auction.CurrenthighBid = message.Amount;
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
