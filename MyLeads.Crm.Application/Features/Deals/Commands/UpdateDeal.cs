using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Deals.Commands
{
    public class UpdateDeal(
        IDealRepository dealRepository,
        IPipelineRepository pipelineRepository,
        IContactRepository contactRepository)
    {
        public async Task<DealResponse?> ExecuteAsync(
          Guid dealId,
          UpdateDealRequest request,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            if(dealId == Guid.Empty)
                throw new ArgumentException("Invalid Deal Id.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.Outcome == DealOutcome.Open)
            {
                throw new ArgumentException(
                    "Use the Reopen Deal operation to reopen a closed Deal.");
            }

            if (request.Outcome == DealOutcome.Lost &&
                string.IsNullOrWhiteSpace(request.LostReason))
            {
                throw new ArgumentException(
                    "Lost reason is required when marking a Deal as Lost.");
            }

            if (request.LostReason != null &&
                request.LostReason.Trim().Length > 500)
            {
                throw new ArgumentException(
                    "Lost reason cannot exceed 500 characters.");
            }


            if (request.Name != null && string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Deal name cannot be empty.");

            if (request.Amount.HasValue && request.Amount.Value < 0)
                throw new ArgumentException("Deal amount cannot be negative.");

            if (request.PipelineId == Guid.Empty)
                throw new ArgumentException("Pipeline ID is required.");

            if (request.PipelineStageId == Guid.Empty)
                throw new ArgumentException("Pipeline stage ID is required.");

            var deal = await dealRepository.GetByIdAsync(
                dealId,
                companyId,
                cancellationToken);

            if (deal is null)
                return null;

            // Lost reason can only be supplied when marking a Deal as Lost
            if (request.LostReason != null &&
                request.Outcome != DealOutcome.Lost)
            {
                throw new ArgumentException(
                    "Lost reason can only be provided when marking a Deal as Lost.");
            }

            // A closed Deal cannot have its outcome changed directly
            if (deal.Outcome != DealOutcome.Open &&
                request.Outcome.HasValue &&
                request.Outcome != deal.Outcome)
            {
                throw new InvalidOperationException(
                    "Reopen the Deal before changing its outcome.");
            }

            if (request.ClearContact && request.ContactId.HasValue)
            {
                throw new ArgumentException(
                    "Cannot assign and clear a Contact in the same request.");
            }

            if (request.ContactId.HasValue)
            {
                var contact = await contactRepository.GetByIdAsync(
                    request.ContactId.Value,
                    companyId,
                    cancellationToken);

                if (contact is null)
                {
                    throw new ArgumentException(
                        "Contact not found for this company.");
                }
            }

            var currentStage = await pipelineRepository.GetStageByIdAsync(
                    companyId,
                    deal.PipelineId,
                    deal.PipelineStageId,
                    cancellationToken);

            if (currentStage is null)
            {
                throw new InvalidOperationException(
                    "The current Deal stage could not be found.");
            }

            if (currentStage.IsFinal &&
                deal.PipelineStageId != request.PipelineStageId)
            {
                throw new InvalidOperationException(
                    "A Deal in a final stage cannot be moved to another stage.");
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

            var stage = await pipelineRepository.GetStageByIdAsync(
                 companyId,
                 request.PipelineId,
                 request.PipelineStageId,
                 cancellationToken);

            if (stage is null)
            {
                throw new InvalidOperationException(
                    "The selected stage does not belong to this pipeline.");
            }

            var effectiveOutcome = request.Outcome ?? deal.Outcome;

            DealOutcome? expectedStageOutcome =
                effectiveOutcome == DealOutcome.Open
                    ? null
                    : effectiveOutcome;


            if (stage.DealOutcome != expectedStageOutcome)
            {
                throw new InvalidOperationException(
                    "Deal outcome must match the selected pipeline stage.");
            }

            if (request.Outcome.HasValue &&
                request.Outcome.Value != DealOutcome.Open &&
                !stage.IsFinal)
            {
                throw new InvalidOperationException(
                    "A Deal can only be marked Won or Lost in a final pipeline stage.");
            }

            var previousStageId = deal.PipelineStageId;

            deal.Name = request.Name?.Trim() ?? deal.Name;
            deal.Description = request.Description?.Trim() ?? deal.Description;
            deal.Amount = request.Amount ?? deal.Amount;
            deal.PipelineId = request.PipelineId;
            deal.PipelineStageId = request.PipelineStageId;
            deal.ExpectedCloseDate = request.ExpectedCloseDate ?? deal.ExpectedCloseDate;

            if (request.Outcome.HasValue)
            {
                if (deal.Outcome == DealOutcome.Open)
                {
                    deal.ClosedAtUtc = DateTime.UtcNow;
                }

                deal.Outcome = request.Outcome.Value;

                if (deal.Outcome == DealOutcome.Lost)
                {
                    deal.LostReason = request.LostReason?.Trim();
                }
                else
                {
                    deal.LostReason = null;
                }
            }

            deal.UpdatedAtUtc = DateTime.UtcNow;

            if (request.ClearContact)
            {
                deal.ContactId = null;
            }
            else if (request.ContactId.HasValue)
            {
                deal.ContactId = request.ContactId.Value;
            }

            var stageChanged = previousStageId != deal.PipelineStageId;

            if (stageChanged)
            {
                var history = new DealStageHistory
                {
                    Id = Guid.NewGuid(),
                    CompanyId = companyId,
                    DealId = deal.Id,
                    PreviousStageId = previousStageId,
                    NewStageId = deal.PipelineStageId,
                    ChangedAtUtc = DateTime.UtcNow
                };

                await dealRepository.AddStageHistoryAsync(
                    history,
                    cancellationToken);

            }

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
                ContactId = deal.ContactId,
                Outcome = deal.Outcome,
                LostReason = deal.LostReason,
                ClosedAtUtc = deal.ClosedAtUtc
            };
        }
    }
}
