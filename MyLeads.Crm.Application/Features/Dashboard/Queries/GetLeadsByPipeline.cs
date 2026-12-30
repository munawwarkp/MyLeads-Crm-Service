using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Dashboard.Queries
{
    public class GetLeadsByPipeline(
        ILeadRepository leadRepository, 
        IPipelineRepository pipelineRepository)
    {
        public async Task<LeadsByPipelineResponse> ExecuteAsync(
             Guid companyId,
             Guid pipelineId,
             Guid? assignedToUserId,
             CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty || pipelineId == Guid.Empty)
                throw new ArgumentException("Invalid company or pipeline ID.");

            var pipeline = await pipelineRepository
                .GetPipelineWithStagesAsync(
                    pipelineId,
                    companyId,
                    cancellationToken);

            if (pipeline == null)
                throw new KeyNotFoundException("Pipeline not found.");

            var leadCounts = await leadRepository.GetLeadCountsByStageAsync(
               companyId,
               pipelineId,
               assignedToUserId,
               cancellationToken);

            var countLookup = leadCounts.ToDictionary(
                x => x.StageId,
                x => x.LeadCount);

            return new LeadsByPipelineResponse
            {
                PipelineId = pipeline.Id,
                PipelineName = pipeline.Name,

                Stages = pipeline.Stages
                   .OrderBy(s => s.DisplayOrder)
                   .Select(s => new LeadStageCountResponse
                   {
                       StageId = s.Id,
                       StageName = s.Name,
                       LeadCount = countLookup.GetValueOrDefault(s.Id, 0)
                   })
                   .ToList()
            };

        }
    }
}
