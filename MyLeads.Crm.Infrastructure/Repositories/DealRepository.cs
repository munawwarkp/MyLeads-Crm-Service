using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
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
    }
}
