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

        Task<List<Notification>> GetByUserAsync(
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default);

    }
}
