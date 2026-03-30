using Contracts;
using MassTransit;
using Microsoft.AspNetCore.SignalR;
using NotificationService.Clients;
using NotificationService.Hubs;

namespace NotificationService.Consumers
{
    public class BidPlacedConsumer : IConsumer<BidPlaced>
    {
        private readonly IHubContext<NotificationHub, INotificationClient> _hubContext;

        public BidPlacedConsumer(IHubContext<NotificationHub, INotificationClient> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task Consume(ConsumeContext<BidPlaced> context)
        {
            return _hubContext.Clients.All.BidPlaced(context.Message);
        }
    }
}
