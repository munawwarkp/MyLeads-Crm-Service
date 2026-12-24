using Microsoft.AspNetCore.SignalR;
using MyLeads.Crm.Api.Hubs;

namespace MyLeads.Crm.Api.Services
{
    public class NotificationPushService(
        IHubContext<NotificationsHub> hubContext)
    {
        public async Task SendNotificationAsync(
           Guid companyId,
           Guid userId,
           object notification)
        {
            var groupName = $"company:{companyId}:user:{userId}";

            await hubContext.Clients
                .Group(groupName)
                .SendAsync("ReceiveNotification", notification);  // 'ReceiveNotification' is the event name that react will listen for
        }
    }
}
