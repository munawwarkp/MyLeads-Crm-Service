using MyLeads.Crm.Application.DTOs.Common;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface INotificationRepository
    {
        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task AddAsync(
           Notification notification,
           CancellationToken cancellationToken = default);

        Task<PagedResponse<Notification>> GetByUserAsync(
            Guid companyId,
            Guid userId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task<Notification?> GetByIdAsync(
            Guid notificationId,
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<int> GetUnreadCountAsync(
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default);

    }
}
