using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Repositories
{
    public class NotificationRepository(
        AppDbContext context): INotificationRepository
    {
        public async Task AddAsync(
            Notification notification,
            CancellationToken cancellationToken = default)
        {
            await context.Notifications.AddAsync(
                notification,
                cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Notification>> GetByUserAsync(
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await context.Notifications
                .Where(n =>
                    n.CompanyId == companyId &&
                    n.UserId == userId)
                .OrderByDescending(n => n.CreatedAtUtc)
                .ToListAsync(cancellationToken);
        }
    }
}
