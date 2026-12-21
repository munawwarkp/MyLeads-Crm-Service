using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Activities.Commands
{
    public class UpdateActivity(
        IActivityRepository activityRepository)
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

            if (request.IsCompleted.HasValue)
                activity.IsCompleted = request.IsCompleted.Value;

            activity.UpdatedAtUtc = DateTime.UtcNow;

            await activityRepository.SaveChangesAsync(cancellationToken);

            return new ActivityResponse
            {
                Id = activity.Id,
                Subject = activity.Subject,
                Type = activity.Type,
                Description = activity.Description,
                DueDateUtc = activity.DueDateUtc,
                IsCompleted = activity.IsCompleted,
                LeadId = activity.LeadId,
                ContactId = activity.ContactId,
                DealId = activity.DealId,
                CreatedAtUtc = activity.CreatedAtUtc,
                UpdatedAtUtc = activity.UpdatedAtUtc
            };
        }
    }
}
