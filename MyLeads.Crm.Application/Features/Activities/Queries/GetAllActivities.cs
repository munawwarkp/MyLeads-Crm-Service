using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.DTOs.Common;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Activities.Queries
{
    public class GetAllActivities(
        IActivityRepository activityRepository)
    {
        public async Task<PagedResponse<ActivityResponse>> ExecuteAsync(
        Guid companyId,
        int pageNumber,
        int pageSize,
        string? search = null,
        CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            var (activities, totalCount) = await activityRepository.GetAllAsync(
                companyId,
                pageNumber,
                pageSize,
                search,
                cancellationToken);

            return new PagedResponse<ActivityResponse>
            {
                Items = activities.Select(activity => new ActivityResponse
                {
                    Id = activity.Id,
                    Subject = activity.Subject,
                    Type = activity.Type,
                    Description = activity.Description,
                    DueDateUtc = activity.DueDateUtc,
                    IsCompleted = activity.IsCompleted,
                    CompletedAtUtc = activity.CompletedAtUtc,
                    LeadId = activity.LeadId,
                    ContactId = activity.ContactId,
                    DealId = activity.DealId,
                    CreatedAtUtc = activity.CreatedAtUtc,
                    UpdatedAtUtc = activity.UpdatedAtUtc,
                    AssignedToUserId = activity.AssignedToUserId,
                    ReminderMinutesBefore = activity.ReminderMinutesBefore,
                    ReminderScheduledAtUtc = activity.ReminderScheduledAtUtc,
                    ReminderSentAtUtc = activity.ReminderSentAtUtc,
                    ReminderStatus = activity.ReminderStatus
                }).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };

        }
    }
}
