using Contracts;

namespace NotificationService.Clients
{
    public interface INotificationClient
    {
        Task AuctionCreated(AuctionCreated auction);
        Task BidPlaced(BidPlaced bid);
    }
}
