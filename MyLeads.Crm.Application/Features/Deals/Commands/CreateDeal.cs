using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Deals.Commands
{
    public class CreateDeal(
        IDealRepository dealRepository,
        IPipelineRepository pipelineRepository,
        IContactRepository contactRepository)
    {
        public async Task<DealResponse> ExecuteAsync(
           CreateDealRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Deal name is required.");

            if (request.Amount < 0)
                throw new ArgumentException("Deal amount cannot be negative.");

            if (request.PipelineId == Guid.Empty)
                throw new ArgumentException("Pipeline ID is required.");

            if (request.PipelineStageId == Guid.Empty)
                throw new ArgumentException("Pipeline stage ID is required.");

            var pipeline = await pipelineRepository.GetByIdAsync(
               request.PipelineId,
               companyId,
               cancellationToken);

            if (pipeline == null ||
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

            if (stage == null)
                throw new ArgumentException(
                    "The selected stage does not belong to this pipeline.");

            if (request.ContactId.HasValue)
            {
                var contact = await contactRepository.GetByIdAsync(
                    request.ContactId.Value,
                    companyId,
                    cancellationToken);

                if (contact is null)
                    throw new ArgumentException(
                        "Contact not found for this company.");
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
                ContactId = request.ContactId
            };

            var history = new DealStageHistory
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                DealId = deal.Id,
                PreviousStageId = null,
                NewStageId = deal.PipelineStageId,
                ChangedAtUtc = DateTime.UtcNow
            };

            await dealRepository.CreateAsync(deal, cancellationToken);

            await dealRepository.AddStageHistoryAsync(
                history,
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
                ContactId = deal.ContactId,
                Outcome = deal.Outcome,
                LostReason = deal.LostReason,
                ClosedAtUtc = deal.ClosedAtUtc
            };
        }
    }
}
