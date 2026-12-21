using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Activities.Commands
{
    public class CreateActivity(
        IActivityRepository activityRepository,
        ILeadRepository leadRepository,
        IDealRepository dealRepository,
        IContactRepository contactRepository)
    {
        public async Task<ActivityResponse> ExecuteAsync(
           CreateActivityRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            if (string.IsNullOrWhiteSpace(request.Subject))
                throw new ArgumentException("Activity subject is required.");

            var associationCount =
                (request.LeadId.HasValue ? 1 : 0) +
                (request.ContactId.HasValue ? 1 : 0) +
                (request.DealId.HasValue ? 1 : 0);

            if (associationCount > 1)
                throw new ArgumentException(
                    "An Activity can be associated with only one CRM record.");

            if (request.LeadId.HasValue)
            {
                var lead = await leadRepository.GetByIdAsync(
                    request.LeadId.Value,
                    companyId,
                    cancellationToken);

                if (lead is null)
                    throw new ArgumentException("Lead not found for this company.");
            }

            if (request.ContactId.HasValue)
            {
                var contact = await contactRepository.GetByIdAsync(
                    request.ContactId.Value,
                    companyId,
                    cancellationToken);

                if (contact is null)
                    throw new ArgumentException("Contact not found for this company.");
            }

            if (request.DealId.HasValue)
            {
                var deal = await dealRepository.GetByIdAsync(
                    request.DealId.Value,
                    companyId,
                    cancellationToken);

                if (deal is null)
                    throw new ArgumentException("Deal not found for this company.");
            }


            var activity = new Activity
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Subject = request.Subject.Trim(),
                Type = request.Type,
                Description = request.Description?.Trim(),
                DueDateUtc = request.DueDateUtc,
                LeadId = request.LeadId,
                ContactId = request.ContactId,
                DealId = request.DealId,
                CreatedAtUtc = DateTime.UtcNow
            };

            await activityRepository.AddAsync(activity, cancellationToken);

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
                CreatedAtUtc = activity.CreatedAtUtc
            };
        }
    }
}
