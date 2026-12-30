using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.DTOs;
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

        public async Task<bool> HasLeadsInPipelineAsync(
            Guid companyId,
            Guid pipelineId,
            CancellationToken cancellationToken = default)
        {
            return await context.Leads.AnyAsync(
                l => l.CompanyId == companyId &&
                     l.PipelineId == pipelineId,
                cancellationToken);
        }



        //dashboard
        public async Task<(int TotalLeads, int NewLeads, int ConvertedLeads)>
        GetDashboardSummaryAsync(
            Guid companyId,
            Guid? assignedToUserId,
            CancellationToken cancellationToken = default)
        {
            var startOfMonth = new DateTime(
               DateTime.UtcNow.Year,
               DateTime.UtcNow.Month,
               1,
               0, 0, 0,
               DateTimeKind.Utc);

            var query = context.Leads
                .Where(l => l.CompanyId == companyId && !l.IsDeleted);

            if (assignedToUserId.HasValue)
            {
                query = query.Where(
                    l => l.AssignedToUserId == assignedToUserId.Value);
            }

            var summary = await query
                .GroupBy(l => 1)
                .Select(g => new
                {
                    TotalLeads = g.Count(),
                    NewLeads = g.Count(
                        l => l.CreatedAtUtc >= startOfMonth),
                    ConvertedLeads = g.Count(
                        l => l.IsConverted)
                })
                .FirstOrDefaultAsync(cancellationToken);

            return summary is null
                ? (0, 0, 0)
                : (summary.TotalLeads, summary.NewLeads, summary.ConvertedLeads);
        }


        public async Task<List<LeadStageCountResponse>> GetLeadCountsByStageAsync(
            Guid companyId,
            Guid pipelineId,
            Guid? assignedToUserId,
            CancellationToken cancellationToken = default)
        {
            var query = context.Leads
                  .Where(l =>
                      l.CompanyId == companyId &&
                      l.PipelineId == pipelineId &&
                      !l.IsDeleted);

            if (assignedToUserId.HasValue)
            {
                query = query.Where(
                    l => l.AssignedToUserId == assignedToUserId.Value);
            }

            return await query
                 .GroupBy(l => new
                 {
                     l.PipelineStageId,
                     l.PipelineStage.Name
                 })
                 .Select(g => new LeadStageCountResponse
                 {
                     StageId = g.Key.PipelineStageId,
                     StageName = g.Key.Name,
                     LeadCount = g.Count()
                 })
                 .OrderBy(x => x.StageName)
                 .ToListAsync(cancellationToken);
        }

        public async Task<List<LeadSearchResult>> SearchLeadsAsync(
            Guid companyId,
            Guid? assignedToUserId,
            string searchTerm,
            int count = 5,
            CancellationToken cancellationToken = default)
        {
            var query = context.Leads
               .Where(l =>
                   l.CompanyId == companyId &&
                   !l.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(l =>
                    l.FirstName.Contains(searchTerm) ||
                    l.LastName.Contains(searchTerm) ||
                    (l.Email != null && l.Email.Contains(searchTerm)) ||
                    (l.CompanyName != null && l.CompanyName.Contains(searchTerm)));
            }

            if (assignedToUserId.HasValue)
            {
                query = query.Where(
                    l => l.AssignedToUserId == assignedToUserId.Value);
            }

            return await query
                .OrderByDescending(l => l.CreatedAtUtc)
                .Take(count)
                .Select(l => new LeadSearchResult
                {
                    Id = l.Id,
                    Name = l.FirstName + " " + l.LastName,
                    Email = l.Email,
                    CompanyName = l.CompanyName
                })
                .ToListAsync(cancellationToken);
        }
    }
}


