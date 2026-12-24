using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Notifications.Commands
{
    public class MarkNotificationAsRead(
        INotificationRepository notificationRepository)
    {
        public async Task ExecuteAsync(
            Guid notificationId,
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            if (notificationId == Guid.Empty)
                throw new ArgumentException("Notification ID is required.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Company ID is required.");

            if (userId == Guid.Empty)
                throw new ArgumentException("User ID is required.");

            var notification = await notificationRepository.GetByIdAsync(
               notificationId,
               companyId,
               userId,
               cancellationToken);

            if (notification == null)
                throw new KeyNotFoundException("Notification not found.");

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAtUtc = DateTime.UtcNow;

                await notificationRepository.SaveChangesAsync(
                    cancellationToken);
            }
            
        }
    }
}
