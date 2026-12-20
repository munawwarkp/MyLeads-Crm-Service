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

            var previousStageId = deal.PipelineStageId;

            deal.Name = request.Name?.Trim() ?? deal.Name;
            deal.Description = request.Description?.Trim() ?? deal.Description;
            deal.Amount = request.Amount ?? deal.Amount;
            deal.PipelineId = request.PipelineId;
            deal.PipelineStageId = request.PipelineStageId;
            deal.ExpectedCloseDate = request.ExpectedCloseDate ?? deal.ExpectedCloseDate;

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
                ContactId = deal.ContactId
            };
        }
    }
}
