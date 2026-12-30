using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using MyLeads.Crm.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Repositories
{
    public class ActivityRepository(
        AppDbContext context) : IActivityRepository
    {
        public async Task AddAsync(
            Activity activity,
            CancellationToken cancellationToken = default)
        {
            await context.Activities.AddAsync(
                           activity,
                           cancellationToken);
        }

        public async Task<(List<Activity> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            int pageNumber,
           int pageSize,
           string? search = null,
            CancellationToken cancellationToken = default)
        {
            var query = context.Activities
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(a =>
                    a.Subject.Contains(search) ||
                        a.Description != null && a.Description.Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
               .OrderByDescending(d => d.CreatedAtUtc)
               .Skip((pageNumber - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync(cancellationToken);

            return (items, totalCount);

            //return await context.Activities
            //   .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            //   .OrderByDescending(a => a.CreatedAtUtc)
            //   .ToListAsync(cancellationToken);
        }

        public async Task<Activity?> GetByIdAsync(
            Guid activityId, 
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.Activities
               .FirstOrDefaultAsync(
                   a => a.Id == activityId &&
                        a.CompanyId == companyId &&
                        !a.IsDeleted,
                   cancellationToken);
        }

        public async Task SaveChangesAsync(
          CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Activity>> GetDueRemindersAsync(
            DateTime nowUtc,
            int batchSize,
            CancellationToken cancellationToken = default)
        {
            return await context.Activities
                .Where(a =>
                    a.ReminderStatus == ReminderStatus.Pending &&
                    a.ReminderScheduledAtUtc <= nowUtc &&
                    !a.IsCompleted &&
                    !a.IsDeleted)
                .OrderBy(a => a.ReminderScheduledAtUtc)
                .Take(batchSize)
                .ToListAsync(cancellationToken);
        }

        //for now one worker instance - future more than one worker isntance , do here atomic database claimint
        public async Task<List<Activity>> ClaimDueRemindersAsync(
             DateTime nowUtc,
             int batchSize,
             CancellationToken cancellationToken = default)
        {
            var reminders = await context.Activities
                .Where(a =>
                    a.ReminderStatus == ReminderStatus.Pending &&
                    a.ReminderScheduledAtUtc <= nowUtc &&
                    !a.IsCompleted &&
                    !a.IsDeleted)
                .OrderBy(a => a.ReminderScheduledAtUtc)
                .Take(batchSize)
                .ToListAsync(cancellationToken);

            foreach (var reminder in reminders)
            {
                reminder.ReminderStatus = ReminderStatus.Processing;
            }

            await context.SaveChangesAsync(cancellationToken);

            return reminders;
        }


        public async Task<List<UpcomingActivityResponse>> GetUpcomingActivitiesAsync(
            Guid companyId,
            Guid? assignedToUserId,
            int count = 10,
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var query = context.Activities
                .Where(a =>
                    a.CompanyId == companyId &&
                    !a.IsDeleted &&
                    !a.IsCompleted &&
                    a.DueDateUtc.HasValue &&
                    a.DueDateUtc.Value > now);

            if (assignedToUserId.HasValue)
            {
                query = query.Where(
                    a => a.AssignedToUserId == assignedToUserId.Value);
            }

            return await query
                .OrderBy(a => a.DueDateUtc)
                .Take(count)
                .Select(a => new UpcomingActivityResponse
                {
                    Id = a.Id,
                    Subject = a.Subject,
                    Type = a.Type,
                    DueDateUtc = a.DueDateUtc!.Value,
                    AssignedToUserId = a.AssignedToUserId,
                    LeadId = a.LeadId,
                    ContactId = a.ContactId,
                    DealId = a.DealId
                })
                .ToListAsync(cancellationToken);
        }


        public async Task<List<RecentActivityResponse>> GetRecentActivitiesAsync(
            Guid companyId,
            Guid? assignedToUserId,
            int count = 10,
            CancellationToken cancellationToken = default)
        {
            var query = context.Activities
                .Where(a =>
                    a.CompanyId == companyId &&
                    !a.IsDeleted);

            if (assignedToUserId.HasValue)
            {
                query = query.Where(
                    a => a.AssignedToUserId == assignedToUserId.Value);
            }

            return await query
                .OrderByDescending(a => a.CreatedAtUtc)
                .Take(count)
                .Select(a => new RecentActivityResponse
                {
                    Id = a.Id,
                    Subject = a.Subject,
                    Type = a.Type,
                    DueDateUtc = a.DueDateUtc,
                    IsCompleted = a.IsCompleted,
                    CreatedAtUtc = a.CreatedAtUtc,
                    AssignedToUserId = a.AssignedToUserId,
                    LeadId = a.LeadId,
                    ContactId = a.ContactId,
                    DealId = a.DealId
                })
                .ToListAsync(cancellationToken);
        }
    }
}
