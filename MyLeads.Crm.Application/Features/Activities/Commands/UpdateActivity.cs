using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Activities.Commands
{
    public class UpdateActivity(
        IActivityRepository activityRepository,
        IReminderJobScheduler reminderJobScheduler)
    {
        public async Task<ActivityResponse?> ExecuteAsync(
           Guid activityId,
           UpdateActivityRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (activityId == Guid.Empty)
                throw new ArgumentException("Invalid Activity ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            if (request is null)
                throw new ArgumentException("Request is required.");

            var activity = await activityRepository.GetByIdAsync(
              activityId,
              companyId,
              cancellationToken);

            if (activity is null)
                return null;

            var existingReminderJobId = activity.ReminderJobId;

            // Determine the final values after applying this update.
            var reminderMinutesBefore = request.ClearReminder
                ? null
                : request.ReminderMinutesBefore ?? activity.ReminderMinutesBefore;

            var dueDateUtc =
                request.DueDateUtc ?? activity.DueDateUtc;

            var assignedToUserId =
                request.AssignedToUserId ?? activity.AssignedToUserId;

            // Validate reminder configuration.
            if (reminderMinutesBefore.HasValue)
            {
                var allowedReminderValues = new[] { 0, 5, 15, 30, 60, 1440 };

                if (!allowedReminderValues.Contains(reminderMinutesBefore.Value))
                {
                    throw new ArgumentException("Invalid reminder interval.");
                }

                if (!dueDateUtc.HasValue)
                {
                    throw new ArgumentException(
                        "A due date is required when a reminder is enabled.");
                }

                if (!assignedToUserId.HasValue ||
                    assignedToUserId == Guid.Empty)
                {
                    throw new ArgumentException(
                        "An assigned user is required when a reminder is enabled.");
                }
            }

            if (request.Subject is not null)
            {
                if (string.IsNullOrWhiteSpace(request.Subject))
                    throw new ArgumentException("Subject cannot be empty.");

                activity.Subject = request.Subject.Trim();
            }

            if (request.Type.HasValue)
                activity.Type = request.Type.Value;

            if (request.Description is not null)
                activity.Description = request.Description.Trim();

            if (request.DueDateUtc.HasValue)
                activity.DueDateUtc = request.DueDateUtc.Value;

            if (request.IsCompleted.HasValue &&
                activity.IsCompleted != request.IsCompleted.Value)
            {
                activity.IsCompleted = request.IsCompleted.Value;

                activity.CompletedAtUtc = request.IsCompleted.Value
                    ? DateTime.UtcNow
                    : null;

                if (request.IsCompleted.Value)
                {
                    activity.ReminderStatus = null;
                    activity.ReminderScheduledAtUtc = null;
                    activity.ReminderSentAtUtc = null;
                }
                else if (activity.ReminderMinutesBefore.HasValue)
                {
                    activity.ReminderStatus = ReminderStatus.Pending;

                    activity.ReminderScheduledAtUtc =
                        activity.DueDateUtc!.Value.AddMinutes(
                            -activity.ReminderMinutesBefore.Value);

                    activity.ReminderSentAtUtc = null;
                }
            }

            if (request.AssignedToUserId.HasValue)
            {
                activity.AssignedToUserId = request.AssignedToUserId.Value;
            }

            if (request.ClearReminder)
            {
                activity.ReminderMinutesBefore = null;
            }
            else if (request.ReminderMinutesBefore.HasValue)
            {
                activity.ReminderMinutesBefore =
                    request.ReminderMinutesBefore.Value;
            }

            var reminderConfigurationChanged =
                request.ReminderMinutesBefore.HasValue ||
                request.DueDateUtc.HasValue ||
                request.AssignedToUserId.HasValue ||
                request.ClearReminder ||
                request.IsCompleted.HasValue;

            if (request.ClearReminder ||
                !activity.ReminderMinutesBefore.HasValue)
            {
                activity.ReminderStatus = null;
                activity.ReminderScheduledAtUtc = null;
                activity.ReminderSentAtUtc = null;
            }
            else if (reminderConfigurationChanged && !activity.IsCompleted)
            {
                activity.ReminderStatus = ReminderStatus.Pending;

                activity.ReminderScheduledAtUtc =
                    activity.DueDateUtc!.Value.AddMinutes(
                        -activity.ReminderMinutesBefore.Value);

                activity.ReminderSentAtUtc = null;
            }

            activity.UpdatedAtUtc = DateTime.UtcNow;

            await activityRepository.SaveChangesAsync(cancellationToken);

            if (reminderConfigurationChanged &&
                !string.IsNullOrEmpty(existingReminderJobId))
            {
                await reminderJobScheduler.CancelAsync(existingReminderJobId);

                activity.ReminderJobId = null;
            }

            if (reminderConfigurationChanged &&
                !activity.IsCompleted &&
                activity.ReminderScheduledAtUtc.HasValue)
            {
                activity.ReminderJobId = await reminderJobScheduler.ScheduleAsync(
                    activity.Id,
                    activity.CompanyId,
                    activity.ReminderScheduledAtUtc.Value);
            }

            if (reminderConfigurationChanged)
            {
                await activityRepository.SaveChangesAsync(cancellationToken);
            }

            return new ActivityResponse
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
            };
        }
    }
}
