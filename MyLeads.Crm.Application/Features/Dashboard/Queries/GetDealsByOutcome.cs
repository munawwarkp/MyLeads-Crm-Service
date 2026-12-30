using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Dashboard.Queries
{
    public class GetDealsByOutcome(
        IDealRepository dealRepository)
    {
        public async Task<List<DealsByOutcomeResponse>> ExecuteAsync(
           Guid companyId,
           Guid? assignedToUserId,
           CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            var dealCounts = await dealRepository
                .GetDealCountsByOutcomeAsync(
                    companyId,
                    assignedToUserId,
                    cancellationToken);

            var countLookup = dealCounts.ToDictionary(
                x => x.Outcome,
                x => x.DealCount);

            return Enum.GetValues<DealOutcome>()
             .Select(outcome => new DealsByOutcomeResponse
             {
                 Outcome = outcome,
                 DealCount = countLookup.GetValueOrDefault(outcome, 0)
             })
             .ToList();
        }
    }
}
