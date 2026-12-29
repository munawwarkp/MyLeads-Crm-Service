using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using MyLeads.Crm.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Repositories
{
    public class DefaultPipelineService(AppDbContext context) : IDefaultPipelineService
    {
        public async Task CreateDefaultPipelinesAsync(
            Guid companyId, 
            CancellationToken cancellationToken = default)
        {
            var existingPipelines = await context.Pipelines
                .Where(p => p.CompanyId == companyId)
                .Select(p => p.Type)
                .ToListAsync(cancellationToken);


            var existingDealStages = await context.PipelineStages
    .Where(s =>
        s.Pipeline.CompanyId == companyId &&
        s.Pipeline.Type == PipelineType.Deal &&
        s.Pipeline.IsDefault &&
        s.IsFinal)
    .ToListAsync(cancellationToken);

            foreach (var stage in existingDealStages)
            {
                if (stage.Name == "Won")
                {
                    stage.DealOutcome = DealOutcome.Won;
                }
                else if (stage.Name == "Lost")
                {
                    stage.DealOutcome = DealOutcome.Lost;
                }
            }


            var pipelinesToCreate = new List<Pipeline>();

            if (!existingPipelines.Contains(PipelineType.Lead))
            {
                pipelinesToCreate.Add(CreateLeadPipeline(companyId));
            }

            if (!existingPipelines.Contains(PipelineType.Deal))
            {
                pipelinesToCreate.Add(CreateDealPipeline(companyId));
            }

            if (pipelinesToCreate.Count > 0)
            {
                await context.Pipelines.AddRangeAsync(
                    pipelinesToCreate,
                    cancellationToken);
            }

            await context.SaveChangesAsync(cancellationToken);

        }

        private static Pipeline CreateLeadPipeline(Guid companyId)
        {
            return new Pipeline
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Name = "Default Lead Pipeline",
                Type = PipelineType.Lead,
                IsDefault = true,
                Stages = [
                    new PipelineStage{
                        Id = Guid.NewGuid(),
                        Name = "New",
                        DisplayOrder = 1
                    },
                     new PipelineStage
                    {
                        Id = Guid.NewGuid(),
                        Name = "Contacted",
                        DisplayOrder = 2
                    },
                    new PipelineStage
                    {
                        Id = Guid.NewGuid(),
                        Name = "Qualified",
                        DisplayOrder = 3
                    }
                    ]
            };
        }

        private static Pipeline CreateDealPipeline(Guid companyId)
        {
            return new Pipeline
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Name = "Default Deal Pipeline",
                Type = PipelineType.Deal,
                IsDefault = true,
                Stages =
                [
                    new PipelineStage
                    {
                        Id = Guid.NewGuid(),
                        Name = "New",
                        DisplayOrder = 1,
                        Probability = 10
                    },
                    new PipelineStage
                    {
                        Id = Guid.NewGuid(),
                        Name = "Proposal",
                        DisplayOrder = 2,
                        Probability = 40
                    },
                    new PipelineStage
                    {
                        Id = Guid.NewGuid(),
                        Name = "Negotiation",
                        DisplayOrder = 3,
                        Probability = 70
                    },
                    new PipelineStage
                    {
                        Id = Guid.NewGuid(),
                        Name = "Won",
                        DisplayOrder = 4,
                        IsFinal = true,
                        Probability = 100,
                        DealOutcome = DealOutcome.Won
                    },
                    new PipelineStage
                    {
                        Id = Guid.NewGuid(),
                        Name = "Lost",
                        DisplayOrder = 5,
                        IsFinal = true,
                        Probability = 0,
                        DealOutcome = DealOutcome.Lost
                    }
                ]
            };
        }
    }
}
