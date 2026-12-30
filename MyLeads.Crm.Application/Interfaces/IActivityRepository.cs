using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface IActivityRepository
    {
        Task AddAsync(
           Activity activity,
           CancellationToken cancellationToken = default);

        Task<Activity?> GetByIdAsync(
            Guid activityId,
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task<(List<Activity> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
             int pageNumber,
            int pageSize,
            string? search = null,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<List<Activity>> GetDueRemindersAsync(
            DateTime nowUtc,
            int batchSize,
            CancellationToken cancellationToken = default);

        Task<List<Activity>> ClaimDueRemindersAsync(
             DateTime nowUtc,
             int batchSize,
             CancellationToken cancellationToken = default);

        //dashboard
        Task<List<UpcomingActivityResponse>> GetUpcomingActivitiesAsync(
            Guid companyId,
            Guid? assignedToUserId,
            int count = 10,
            CancellationToken cancellationToken = default);

        Task<List<RecentActivityResponse>> GetRecentActivitiesAsync(
            Guid companyId,
            Guid? assignedToUserId,
            int count = 10,
            CancellationToken cancellationToken = default);
    }
}
