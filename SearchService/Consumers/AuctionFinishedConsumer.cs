using MassTransit;
using MongoDB.Entities;
using Contracts;
using SearchService.Models;

namespace SearchService.Consumers
{
    public class AuctionFinishedConsumer : IConsumer<AuctionFinished>
    {
        public async Task Consume(ConsumeContext<AuctionFinished> context)
        {
            var message = context.Message;
            var db = await DB.InitAsync("Search");

            var auction = await db.Find<Item>().OneAsync(message.AuctionId);

            if(message.ItemSold)
            {
                auction.Winner = message.Winner;
                auction.SoldAmount = message.Amount;
            }

            auction.Status = "Finished";

            await db.SaveAsync(auction);
        }
    }
}
