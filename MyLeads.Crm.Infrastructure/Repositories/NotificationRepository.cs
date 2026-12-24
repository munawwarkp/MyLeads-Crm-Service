using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.DTOs.Common;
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

        public async Task<PagedResponse<Notification>> GetByUserAsync(
            Guid companyId,
            Guid userId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = context.Notifications
                .Where(n =>
                    n.CompanyId == companyId &&
                    n.UserId == userId);

            var totalCount = await query.CountAsync(cancellationToken);

            var notifications = await query
                .OrderByDescending(n => n.CreatedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResponse<Notification>
            {
                Items = notifications,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<Notification?> GetByIdAsync(
            Guid notificationId,
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await context.Notifications
                    .FirstOrDefaultAsync(n =>
                        n.Id == notificationId &&
                        n.CompanyId == companyId &&
                        n.UserId == userId,
                        cancellationToken);
        }

        public async Task<int> GetUnreadCountAsync(
            Guid companyId,
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            return await context.Notifications
                .CountAsync(n =>
                    n.CompanyId == companyId &&
                    n.UserId == userId &&
                    !n.IsRead,
                    cancellationToken);
        }
    }
}
