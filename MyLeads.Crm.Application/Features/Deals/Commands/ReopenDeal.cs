using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Deals.Commands
{
    public class ReopenDeal(
        IDealRepository dealRepository,
        IPipelineRepository pipelineRepository)
    {
        public async Task<DealResponse?> ExecuteAsync(
            Guid dealId,
            ReOpenDealRequest request,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            if (dealId == Guid.Empty)
                throw new ArgumentException("Invalid Deal ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.TargetStageId == Guid.Empty)
                throw new ArgumentException("Target stage is required.");

            if (string.IsNullOrWhiteSpace(request.Reason))
                throw new ArgumentException("Reopen reason is required.");

            if (request.Reason.Trim().Length > 200)
                throw new ArgumentException("Reopen reason cannot exceed 200 characters.");

            if (request.Notes?.Trim().Length > 1000)
                throw new ArgumentException("Reopen notes cannot exceed 1000 characters.");

            var deal = await dealRepository.GetByIdAsync(
              dealId,
              companyId,
              cancellationToken);

            if (deal is null)
                return null;

            var currentStage = await pipelineRepository.GetStageByIdAsync(
                    companyId,
                    deal.PipelineId,
                    deal.PipelineStageId,
                    cancellationToken);

            if (currentStage is null || !currentStage.IsFinal)
                throw new InvalidOperationException(
                    "Only closed Deals can be reopened.");

            var targetStage = await pipelineRepository.GetStageByIdAsync(
                companyId,
                deal.PipelineId,
                request.TargetStageId,
                cancellationToken);

            if (targetStage is null || targetStage.IsFinal)
                throw new InvalidOperationException(
                    "Invalid target stage for reopening.");

            var previousStageId = deal.PipelineStageId;

            deal.PipelineStageId = request.TargetStageId;

            // Reset closing information
            deal.Outcome = DealOutcome.Open;
            deal.LostReason = null;
            deal.ClosedAtUtc = null;

            deal.UpdatedAtUtc = DateTime.UtcNow;

            var stageHistory = new DealStageHistory
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                DealId = deal.Id,
                PreviousStageId = previousStageId,
                NewStageId = request.TargetStageId,
                ChangedAtUtc = DateTime.UtcNow
            };

            var reopenHistory = new DealReopenHistory
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                DealId = deal.Id,
                PreviousStageId = previousStageId,
                NewStageId = request.TargetStageId,
                Reason = request.Reason.Trim(),
                Notes = request.Notes?.Trim(),
                ReopenedAtUtc = DateTime.UtcNow
            };

            await dealRepository.AddStageHistoryAsync(
               stageHistory,
               cancellationToken);

            await dealRepository.AddReopenHistoryAsync(
               reopenHistory,
               cancellationToken);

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
                Outcome = deal.Outcome,
                LostReason = deal.LostReason,
                ClosedAtUtc = deal.ClosedAtUtc
            };


        }
    }
}
