using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Dashboard.Queries
{
    public class GetDashboardSummary(
        ILeadRepository leadRepository,
        IDealRepository dealRepository)
    {
        public async Task<DashboardSummaryResponse> ExecuteAsync(
             Guid companyId,
             Guid? assignedToUserId,
             CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            var leadSummary = await leadRepository.GetDashboardSummaryAsync(
                companyId,
                assignedToUserId,
                cancellationToken);

            var dealSummary = await dealRepository.GetDashboardSummaryAsync(
                companyId,
                assignedToUserId,
                cancellationToken);

            return new DashboardSummaryResponse
            {
                TotalLeads = leadSummary.TotalLeads,
                NewLeads = leadSummary.NewLeads,
                ConvertedLeads = leadSummary.ConvertedLeads,

                TotalDeals = dealSummary.TotalDeals,
                OpenDeals = dealSummary.OpenDeals,
                WonDeals = dealSummary.WonDeals,
                LostDeals = dealSummary.LostDeals,

                OpenPipelineValue = dealSummary.OpenPipelineValue,
                WonRevenue = dealSummary.WonRevenue
            };
        }
    }
}
