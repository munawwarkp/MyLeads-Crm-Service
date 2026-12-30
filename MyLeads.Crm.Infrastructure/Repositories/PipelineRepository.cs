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
    public class PipelineRepository(AppDbContext context) : IPipelineRepository
    {
        public async Task<Pipeline> CreatePipelineAsync(
            Pipeline pipeline,
            CancellationToken cancellationToken = default)
        {
            await context.AddAsync(pipeline, cancellationToken);
            await context.SaveChangesAsync();

            return pipeline;
        }

        public async Task<bool> ExistsByNameAndTypeAsync(
            Guid companyId,
            string name,
            PipelineType type,
            Guid? excludePipelineId = null,
            CancellationToken cancellationToken = default)
        {
            return await context.Pipelines.AnyAsync(
                p => p.CompanyId == companyId
                     && p.Name == name
                     && p.Type == type
                    && (excludePipelineId == null || 
                        p.Id != excludePipelineId),
                cancellationToken);
        }

        public async Task<List<Pipeline>> GetAllByCompanyIdAsync(
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.Pipelines
                .Where(p => p.CompanyId == companyId)
                .OrderByDescending(p => p.CreatedAtUtc)
                .ToListAsync(cancellationToken);
        }

        public async Task<Pipeline?> GetByIdAsync(
            Guid pipelineId,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.Pipelines
                .FirstOrDefaultAsync(
                    p => p.Id == pipelineId &&
                         p.CompanyId == companyId,
                    cancellationToken);
        }

        public async Task<PipelineStage?> GetStageByIdAsync(
            Guid companyId, Guid pipelineId, Guid stageId, CancellationToken cancellationToken = default)
        {
            return await context.PipelineStages
                .FirstOrDefaultAsync(
                    s => s.Id == stageId &&
                         s.PipelineId == pipelineId &&
                         s.Pipeline.CompanyId == companyId,
                    cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }


        public async Task<Pipeline?> GetPipelineWithStagesAsync(
            Guid pipelineId,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.Pipelines
                .Include(p => p.Stages)
                .FirstOrDefaultAsync(
                    p => p.Id == pipelineId &&
                         p.CompanyId == companyId,
                    cancellationToken);
        }


        public async Task<PipelineStage> CreateStageAsync(
            PipelineStage stage,
            CancellationToken cancellationToken = default)
        {
            await context.PipelineStages.AddAsync(
                stage,
                cancellationToken);

            return stage;
        }

        public async Task<List<PipelineStage>> GetStagesByPipelineIdAsync(
             Guid pipelineId,
             Guid companyId,
             CancellationToken cancellationToken = default)
        {
            return await context.PipelineStages
                .Where(s =>
                    s.PipelineId == pipelineId &&
                    s.Pipeline.CompanyId == companyId)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync(cancellationToken);
        }


        public async Task DeleteStageAsync(
            PipelineStage stage,
            CancellationToken cancellationToken = default)
        {
            context.PipelineStages.Remove(stage);

            await context.SaveChangesAsync(cancellationToken);
        }


        public async Task DeletePipelineAsync(
            Pipeline pipeline,
            CancellationToken cancellationToken = default)
        {
            context.Pipelines.Remove(pipeline);

            await context.SaveChangesAsync(cancellationToken);
        }

        //public async Task<Pipeline?> UpdateAsync(
        //    Pipeline pipeline,
        //    CancellationToken cancellationToken = default)
        //{

        //}
    }
}
