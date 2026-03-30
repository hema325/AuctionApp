using BidService.Models;
using Contracts;
using MassTransit;
using MongoDB.Entities;

namespace BidService.Consumers
{
    public class AuctionCreatedConsumer : IConsumer<AuctionCreated>
    {
        public async Task Consume(ConsumeContext<AuctionCreated> context)
        {
            var db = await DB.InitAsync("Bids");
            var auction = new Auction
            {
                ID = context.Message.Id.ToString(),
                AuctionEnd = context.Message.AuctionEnd,
                Seller = context.Message.Seller,
                ReservePrice = context.Message.ReservePrice,
                Finished = context.Message.AuctionEnd < DateTime.UtcNow
            };
        
            await db.SaveAsync(auction);
        }
    }
}
