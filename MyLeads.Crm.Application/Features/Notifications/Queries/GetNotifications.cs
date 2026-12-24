using MyLeads.Crm.Application.DTOs.Common;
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
        public async Task<PagedResponse<Notification>> ExecuteAsync(
           Guid companyId,
           Guid userId,
           int pageNumber,
           int pageSize,
           CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Company ID is required.");

            if (userId == Guid.Empty)
                throw new ArgumentException("User ID is required.");

            if (pageNumber < 1)
                throw new ArgumentException("Page number must be at least 1.");

            return await notificationRepository.GetByUserAsync(
                companyId,
                userId,
                pageNumber,
                pageSize,
                cancellationToken);
        }
    }
}
