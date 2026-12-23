using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Notifications.Queries
{
    public class GetNotifications(
        INotificationRepository notificationRepository)
    {
        public async Task<List<Notification>> ExecuteAsync(
           Guid companyId,
           Guid userId,
           CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Company ID is required.");

            if (userId == Guid.Empty)
                throw new ArgumentException("User ID is required.");


            return await notificationRepository.GetByUserAsync(
                companyId,
                userId,
                cancellationToken);
        }
    }
}
