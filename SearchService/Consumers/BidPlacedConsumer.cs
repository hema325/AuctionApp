using Contracts;
using MassTransit;
using MongoDB.Entities;
using SearchService.Models;

namespace SearchService.Consumers
{
    public class BidPlacedConsumer : IConsumer<BidPlaced>
    {
        public async Task Consume(ConsumeContext<BidPlaced> context)
        {
            var message = context.Message;

            var db = await DB.InitAsync("Search");
            var auction = await db.Find<Item>().OneAsync(message.AuctionId);

            if (context.Message.BidStatus.Contains("Accepted")
           && context.Message.Amount > auction.CurrenthighBid)
            {
                auction.CurrenthighBid = context.Message.Amount;
                await db.SaveAsync(auction);
            }
        }
    }
}
