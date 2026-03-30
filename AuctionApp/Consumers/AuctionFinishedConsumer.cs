using AuctionService.Data;
using AuctionService.Enums;
using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Consumers
{
    public class AuctionFinishedConsumer : IConsumer<AuctionFinished>
    {
        private readonly AppDbContext _dbContext;

        public AuctionFinishedConsumer(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Consume(ConsumeContext<AuctionFinished> context)
        {
            var message = context.Message;
            var auction = await _dbContext.Auctions.FirstOrDefaultAsync(a => a.Id == Guid.Parse(message.AuctionId));

            if(message.ItemSold)
            {
                auction.Winner = message.Winner;
                auction.SoldAmount = message.Amount;
            }

            auction.Status = auction.ReservePrice > message.Amount ? Status.Finished : Status.ReserveNotMet;

            await _dbContext.SaveChangesAsync();
        }
    }
}
