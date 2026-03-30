using Microsoft.AspNetCore.SignalR;
using NotificationService.Clients;

namespace NotificationService.Hubs
{
    public class NotificationHub: Hub<INotificationClient>
    {
        
    }
}
