using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Queries
{
    public class GetPipelineStages(
        IPipelineRepository pipelineRepository)
    {
        public async Task<List<PipelineStageResponse>?> ExecuteAsync(
           Guid pipelineId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            var pipeline = await pipelineRepository.GetByIdAsync(
               pipelineId,
               companyId,
               cancellationToken);

            if (pipeline is null)
                return null;

            var stages = await pipelineRepository.GetStagesByPipelineIdAsync(
               pipelineId,
               companyId,
               cancellationToken);

            return stages.Select(stage => new PipelineStageResponse
            {
                Id = stage.Id,
                PipelineId = stage.PipelineId,
                Name = stage.Name,
                DisplayOrder = stage.DisplayOrder,
                IsFinal = stage.IsFinal,
                Probability = stage.Probability,
                DealOutcome = stage.DealOutcome,
                CreatedAtUtc = stage.CreatedAtUtc
            }).ToList();

        }
    }
}
