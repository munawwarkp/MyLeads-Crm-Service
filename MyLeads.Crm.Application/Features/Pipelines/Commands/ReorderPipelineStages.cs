using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Commands
{
    public class ReorderPipelineStages(
        IPipelineRepository pipelineRepository)
    {
        public async Task<bool> ExecuteAsync(
           Guid pipelineId,
           ReorderPipelineStagesRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (request.StageIds is null)
                throw new ArgumentException("Stage IDs are required.");

            var pipeline = await pipelineRepository.GetByIdAsync(
                pipelineId,
                companyId,
                cancellationToken);

            if (pipeline is null)
                return false;

            var stages = await pipelineRepository.GetStagesByPipelineIdAsync(
              pipelineId,
              companyId,
              cancellationToken);

            if (request.StageIds.Count != stages.Count)
            {
                throw new ArgumentException(
                    "All pipeline stage IDs must be provided.");
            }


            if (request.StageIds.Distinct().Count() != request.StageIds.Count)
            {
                throw new ArgumentException(
                    "Duplicate stage IDs are not allowed.");
            }

            var existingStageIds = stages
               .Select(s => s.Id)
               .ToHashSet();

            if (!existingStageIds.SetEquals(request.StageIds))
            {
                throw new ArgumentException(
                    "All stage IDs must belong to this pipeline.");
            }

            for (int i = 0; i < request.StageIds.Count; i++)
            {
                var stage = stages.First(s => s.Id == request.StageIds[i]);
                stage.DisplayOrder = i;
            }

            await pipelineRepository.SaveChangesAsync(cancellationToken);

            return true;

        }
    }
}
