using Microsoft.AspNetCore.SignalR;
using MyLeads.Crm.Api.Hubs;
using MyLeads.Crm.Application.Interfaces;

namespace MyLeads.Crm.Api.Services
{
    public class NotificationPushService(
        IHubContext<NotificationsHub> hubContext): INotificationPushService
    {
        public async Task SendNotificationAsync(
           Guid companyId,
           Guid userId,
           object notification)
        {
            var groupName = $"company:{companyId}:user:{userId}";

            Console.WriteLine($"Sending SignalR notification to: {groupName}");

            await hubContext.Clients
                .Group(groupName)
                .SendAsync("ReceiveNotification", notification);  // 'ReceiveNotification' is the event name that react will listen for

            Console.WriteLine("SignalR notification sent.");

        }
    }
}
