using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Leads.Commands
{
    public class ConvertLead(
        ILeadRepository leadRepository,
        IDealRepository dealRepository,
        IPipelineRepository pipelineRepository,
        IContactRepository contactRepository)
    {
        public async Task<DealResponse?> ExecuteAsync(
            Guid leadId,
            ConvertLeadRequest request,
            Guid companyId,
            Guid userId,
            bool canViewAll,
            CancellationToken cancellationToken = default)
        {
            if (leadId == Guid.Empty)
                throw new ArgumentException("Invalid Lead ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Deal name is required.");

            if (request.Amount < 0)
                throw new ArgumentException("Deal amount cannot be negative.");

            if (request.PipelineId == Guid.Empty)
                throw new ArgumentException("Pipeline is required.");

            if (request.PipelineStageId == Guid.Empty)
                throw new ArgumentException("Pipeline stage is required.");

            var lead = await leadRepository.GetByIdAsync(
                leadId,
                companyId,
                cancellationToken);

            if (lead is null)
                return null;

            if (lead.IsConverted)
                throw new InvalidOperationException(
                    "This Lead has already been converted into a Deal.");

            if (!canViewAll && lead.AssignedToUserId != userId)
            {
                throw new UnauthorizedAccessException(
                    "You can only convert Leads assigned to you.");
            }

            var pipeline = await pipelineRepository.GetByIdAsync(
                request.PipelineId,
                companyId,
                cancellationToken);

            if (pipeline is null ||
                pipeline.Type != PipelineType.Deal ||
                !pipeline.IsActive)
            {
                throw new InvalidOperationException(
                    "Invalid or inactive Deal pipeline.");
            }

            var targetStage = await pipelineRepository.GetStageByIdAsync(
                companyId,
                request.PipelineId,
                request.PipelineStageId,
                cancellationToken);

            if (targetStage is null || targetStage.IsFinal)
            {
                throw new InvalidOperationException(
                    "Invalid target stage for Deal conversion.");
            }

            Contact? contact = null;

            if (!string.IsNullOrWhiteSpace(lead.Email))
            {
                contact = await contactRepository.GetByEmailAsync(
                    lead.Email.Trim(),
                    companyId,
                    cancellationToken);
            }

            if (contact is null)
            {
                contact = new Contact
                {
                    Id = Guid.NewGuid(),
                    CompanyId = companyId,
                    FirstName = lead.FirstName,
                    LastName = lead.LastName,
                    Email = lead.Email?.Trim(),
                    Phone = lead.Phone,
                    JobTitle = lead.JobTitle,
                    CreatedAtUtc = DateTime.UtcNow
                };

                await contactRepository.AddAsync(contact, cancellationToken);
            }


            var deal = new Deal
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                Amount = request.Amount,
                PipelineId = request.PipelineId,
                PipelineStageId = request.PipelineStageId,
                ExpectedCloseDate = request.ExpectedCloseDate,
                CreatedAtUtc = DateTime.UtcNow,
                ContactId = contact.Id,
                AssignedToUserId = lead.AssignedToUserId
            };

            await dealRepository.CreateAsync(deal, cancellationToken);

            var history = new DealStageHistory
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                DealId = deal.Id,
                PreviousStageId = null,
                NewStageId = deal.PipelineStageId,
                ChangedAtUtc = DateTime.UtcNow
            };

            await dealRepository.AddStageHistoryAsync(
                history,
                cancellationToken);

            lead.IsConverted = true;
            lead.ConvertedAtUtc = DateTime.UtcNow;

            await dealRepository.SaveChangesAsync(cancellationToken);


            return new DealResponse
            {
                Id = deal.Id,
                Name = deal.Name,
                Description = deal.Description,
                Amount = deal.Amount,
                PipelineId = deal.PipelineId,
                PipelineStageId = deal.PipelineStageId,
                ExpectedCloseDate = deal.ExpectedCloseDate,
                CreatedAtUtc = deal.CreatedAtUtc,
                ContactId = deal.ContactId
            };
        }
    }
}
