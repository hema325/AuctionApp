using Contracts;
using MassTransit;
using Microsoft.AspNetCore.SignalR;
using NotificationService.Clients;
using NotificationService.Hubs;

namespace NotificationService.Consumers
{
    public class AuctionCreatedConsumer : IConsumer<AuctionCreated>
    {
        private readonly IHubContext<NotificationHub, INotificationClient> _hubContext;

        public AuctionCreatedConsumer(IHubContext<NotificationHub, INotificationClient> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task Consume(ConsumeContext<AuctionCreated> context)
        {
            return _hubContext.Clients.All.AuctionCreated(context.Message);
        }
    }
}
