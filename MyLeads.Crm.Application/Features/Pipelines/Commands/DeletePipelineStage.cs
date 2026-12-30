using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Commands
{
    public class DeletePipelineStage(
        IPipelineRepository pipelineRepository,
        ILeadRepository leadRepository,
        IDealRepository dealRepository)
    {
        public async Task<bool> ExecuteAsync(
          Guid pipelineId,
          Guid stageId,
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
                return false;

            var stage = await pipelineRepository.GetStageByIdAsync(
                 companyId,
                 pipelineId,
                 stageId,
                 cancellationToken);

            if (stage is null)
                return false;

            var hasLeads = await leadRepository.HasActiveLeadsInStageAsync(
                companyId,
                pipelineId,
                stageId,
                cancellationToken);

            if (hasLeads)
            {
                throw new InvalidOperationException(
                    "Cannot delete this stage because active Leads are using it.");
            }

            var hasDeals = await dealRepository.HasActiveDealsInStageAsync(
                 companyId,
                 pipelineId,
                 stageId,
                 cancellationToken);

            if (hasDeals)
            {
                throw new InvalidOperationException(
                    "Cannot delete this stage because active Deals are using it.");
            }

            await pipelineRepository.DeleteStageAsync(
                stage,cancellationToken);


            return true;
        }
    }
}
