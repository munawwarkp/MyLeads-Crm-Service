using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Deals.Queries
{
    public class GetDealById(
        IDealRepository dealRepository)
    {
        public async Task<DealResponse?> ExecuteAsync(
            Guid dealId,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            var deal = await dealRepository.GetByIdAsync(
                dealId,
                companyId,
                cancellationToken);

            if (deal == null)
                return null;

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
