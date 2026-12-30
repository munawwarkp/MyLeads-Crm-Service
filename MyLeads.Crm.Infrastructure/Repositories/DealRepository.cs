using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using MyLeads.Crm.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Repositories
{
    public class DealRepository(
        AppDbContext context) : IDealRepository
    {
        public async Task<Deal> CreateAsync(
            Deal deal, CancellationToken cancellationToken = default)
        {
            await context.Deals.AddAsync(deal, cancellationToken);

            //await context.SaveChangesAsync(cancellationToken);

            return deal;

        }

        public async Task<Deal?> GetByIdAsync(
            Guid dealId, Guid companyId, CancellationToken cancellationToken = default)
        {
            return await context.Deals
                    .FirstOrDefaultAsync(
                        d => d.Id == dealId &&
                            d.CompanyId == companyId &&
                            !d.IsDeleted,
                        cancellationToken);
        }

        public async Task<(List<Deal> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            Guid? userId,
            int pageNumber,
            int pageSize,
            string? search = null,
            Guid? pipelineId = null,
            Guid? stageId = null,
            CancellationToken cancellationToken = default)
        {
            var query = context.Deals
                .Where(d => d.CompanyId == companyId && !d.IsDeleted);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(d =>
                    d.Name.Contains(search) ||
                    (d.Description != null && d.Description.Contains(search)));
            }

            if (pipelineId.HasValue)
                query = query.Where(d => d.PipelineId == pipelineId.Value);

            if (stageId.HasValue)
                query = query.Where(d => d.PipelineStageId == stageId.Value);

            if (userId.HasValue)
            {
                query = query.Where(d => d.AssignedToUserId == userId.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(d => d.CreatedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddStageHistoryAsync(
            DealStageHistory history,
            CancellationToken cancellationToken = default)
        {
            await context.DealStageHistories.AddAsync(
                history,
                cancellationToken);
        }

        public async Task<List<DealStageHistory>> GetStageHistoryAsync(
            Guid dealId,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.DealStageHistories
                .Where(h => h.DealId == dealId &&
                            h.CompanyId == companyId)
                .OrderByDescending(h => h.ChangedAtUtc)
                .ToListAsync(cancellationToken);
        }

        public async Task AddReopenHistoryAsync(
            DealReopenHistory history,
            CancellationToken cancellationToken = default)
        {
            await context.DealReopenHistories.AddAsync(
                history,
                cancellationToken);
        }

        public async Task<List<DealReopenHistory>> GetReopenHistoryAsync(
            Guid dealId,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.DealReopenHistories
                .Where(h => h.DealId == dealId &&
                            h.CompanyId == companyId)
                .OrderByDescending(h => h.ReopenedAtUtc)
                .ToListAsync(cancellationToken);
        }


        public async Task<bool> HasActiveDealsInStageAsync(
            Guid companyId,
            Guid pipelineId,
            Guid stageId,
            CancellationToken cancellationToken = default)
        {
            return await context.Deals.AnyAsync(
                d => d.CompanyId == companyId &&
                     d.PipelineId == pipelineId &&
                     d.PipelineStageId == stageId &&
                     !d.IsDeleted,
                cancellationToken);
        }

        public async Task<bool> HasDealsInPipelineAsync(
            Guid companyId,
            Guid pipelineId,
            CancellationToken cancellationToken = default)
        {
            return await context.Deals.AnyAsync(
                d => d.CompanyId == companyId &&
                     d.PipelineId == pipelineId,
                cancellationToken);
        }


        public async Task<(
            int TotalDeals,
            int OpenDeals,
            int WonDeals,
            int LostDeals,
            decimal OpenPipelineValue,
            decimal WonRevenue)>
            GetDashboardSummaryAsync(
                Guid companyId,
                Guid? assignedToUserId,
                CancellationToken cancellationToken = default)
        {
            var query = context.Deals
                .Where(d => d.CompanyId == companyId && !d.IsDeleted);

            if (assignedToUserId.HasValue)
            {
                query = query.Where(
                    d => d.AssignedToUserId == assignedToUserId.Value);
            }

            var summary = await query
                .GroupBy(d => 1)
                .Select(g => new
                {
                    TotalDeals = g.Count(),

                    OpenDeals = g.Count(
                        d => d.Outcome == DealOutcome.Open),

                    WonDeals = g.Count(
                        d => d.Outcome == DealOutcome.Won),

                    LostDeals = g.Count(
                        d => d.Outcome == DealOutcome.Lost),

                    OpenPipelineValue = g
                        .Where(d => d.Outcome == DealOutcome.Open)
                        .Sum(d => (decimal?)d.Amount) ?? 0,

                    WonRevenue = g
                        .Where(d => d.Outcome == DealOutcome.Won)
                        .Sum(d => (decimal?)d.Amount) ?? 0
                })
                .FirstOrDefaultAsync(cancellationToken);

            return summary is null
                ? (0, 0, 0, 0, 0m, 0m)
                : (
                    summary.TotalDeals,
                    summary.OpenDeals,
                    summary.WonDeals,
                    summary.LostDeals,
                    summary.OpenPipelineValue,
                    summary.WonRevenue
                );
        }


        public async Task<List<DealsByOutcomeResponse>> GetDealCountsByOutcomeAsync(
            Guid companyId,
            Guid? assignedToUserId,
            CancellationToken cancellationToken = default)
        {
            var query = context.Deals
                .Where(d => d.CompanyId == companyId && !d.IsDeleted);

            if (assignedToUserId.HasValue)
            {
                query = query.Where(
                    d => d.AssignedToUserId == assignedToUserId.Value);
            }

            return await query
                .GroupBy(d => d.Outcome)
                .Select(g => new DealsByOutcomeResponse
                {
                    Outcome = g.Key,
                    DealCount = g.Count()
                })
                .ToListAsync(cancellationToken);
        }

        //global search
        public async Task<List<DealSearchResult>> SearchDealsAsync(
            Guid companyId,
            Guid? assignedToUserId,
            string searchTerm,
            int count = 5,
            CancellationToken cancellationToken = default)
        {
            var query = context.Deals
                .Where(d =>
                    d.CompanyId == companyId &&
                    !d.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(d =>
                    d.Name.Contains(searchTerm) ||
                    (d.Description != null && d.Description.Contains(searchTerm)));
            }

            if (assignedToUserId.HasValue)
            {
                query = query.Where(
                    d => d.AssignedToUserId == assignedToUserId.Value);
            }

            return await query
                .OrderByDescending(d => d.CreatedAtUtc)
                .Take(count)
                .Select(d => new DealSearchResult
                {
                    Id = d.Id,
                    Name = d.Name,
                    Amount = d.Amount,
                    Outcome = d.Outcome
                })
                .ToListAsync(cancellationToken);
        }
    }
}
