using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Deals.Queries
{
    public class GetDealStageHistory(
        IDealRepository dealRepository)
    {
        public async Task<List<DealStageHistoryResponse>> ExecuteAsync(
            Guid dealId,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            if (dealId == Guid.Empty)
                throw new ArgumentException("Invalid Deal ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            var deal = await dealRepository.GetByIdAsync(
                 dealId,
                 companyId,
                 cancellationToken);

            if (deal is null)
                throw new KeyNotFoundException("Deal not found.");

            var histories = await dealRepository.GetStageHistoryAsync(
                 dealId,
                 companyId,
                 cancellationToken);

            return histories.Select(h => new DealStageHistoryResponse
            {
                Id = h.Id,
                DealId = h.DealId,
                PreviousStageId = h.PreviousStageId,
                NewStageId = h.NewStageId,
                ChangedAtUtc = h.ChangedAtUtc
            }).ToList();
        }
    }
}
