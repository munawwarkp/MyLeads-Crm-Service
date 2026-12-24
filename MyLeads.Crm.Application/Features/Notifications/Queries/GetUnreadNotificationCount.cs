using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Notifications.Queries
{
    public class GetUnreadNotificationCount(
        INotificationRepository notificationRepository)
    {
        public async Task<int> ExecuteAsync(
          Guid companyId,
          Guid userId,
          CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Company ID is required.");

            if (userId == Guid.Empty)
                throw new ArgumentException("User ID is required.");

            return await notificationRepository.GetUnreadCountAsync(
                companyId,
                userId,
                cancellationToken);
        }
    }
}
