using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Activities.Queries
{
    public class GetActivityById(
        IActivityRepository activityRepository)
    {
        public async Task<ActivityResponse?> ExecuteAsync(
           Guid activityId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            var activity = await activityRepository.GetByIdAsync(
               activityId,
               companyId,
               cancellationToken);

            if (activity is null)
                return null;

            return new ActivityResponse
            {
                Id = activity.Id,
                Subject = activity.Subject,
                Type = activity.Type,
                Description = activity.Description,
                DueDateUtc = activity.DueDateUtc,
                IsCompleted = activity.IsCompleted,
                CompletedAtUtc= activity.CompletedAtUtc,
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
            };
        }
    }
}
