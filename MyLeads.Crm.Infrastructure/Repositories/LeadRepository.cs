using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Repositories
{
    public class LeadRepository (AppDbContext context): ILeadRepository
    {
        public async Task<Lead> CreateAsync(Lead lead, CancellationToken cancellationToken = default)
        {
             await context.Leads.AddAsync(lead, cancellationToken);

             await context.SaveChangesAsync();

            return lead;

        }

        public async Task<Lead?> GetByIdAsync(
            Guid leadId, Guid companyId, CancellationToken cancellationToken = default)
        {
            return await context.Leads.FirstOrDefaultAsync(
                    l => l.Id == leadId &&
                    l.CompanyId == companyId &&
                    !l.IsDeleted,
                    cancellationToken);
        }

        public async Task<(List<Lead> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            Guid? userId,
            int pageNumber,
            int pageSize,
            string? search = null,
            Guid? pipelineId = null,
            Guid? stageId = null,
            CancellationToken cancellationToken = default)
        {
            var query = context.Leads
                 .Where(l => l.CompanyId == companyId && !l.IsDeleted);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(l =>
                    l.FirstName.Contains(search) ||
                    l.LastName.Contains(search) ||
                    (l.Email != null && l.Email.Contains(search)) ||
                    l.CompanyName != null && l.CompanyName.Contains(search));
            }

            if (pipelineId.HasValue)
            {
                query = query.Where(l => l.PipelineId == pipelineId.Value);
            }

            if (stageId.HasValue)
            {
                query = query.Where(l => l.PipelineStageId == stageId.Value);
            }

            if (userId.HasValue)
            {
                query = query.Where(x => x.AssignedToUserId == userId.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(l => l.CreatedAtUtc)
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

        public async Task<bool> HasActiveLeadsInStageAsync(
              Guid companyId,
              Guid pipelineId,
              Guid stageId,
              CancellationToken cancellationToken = default)
        {
            return await context.Leads.AnyAsync(
                l => l.CompanyId == companyId &&
                     l.PipelineId == pipelineId &&
                     l.PipelineStageId == stageId &&
                     !l.IsDeleted,
                cancellationToken);
        }
    }
}


