using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Commands
{
    public class DeletePipeline(
        IPipelineRepository pipelineRepository,
        ILeadRepository leadRepository,
        IDealRepository dealRepository)
    {
        public async Task<bool> ExecuteAsync(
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
                return false;

            if (pipeline.IsDefault)
            {
                throw new InvalidOperationException(
                    "Default pipelines cannot be deleted.");
            }

            var hasLeads = await leadRepository.HasLeadsInPipelineAsync(
                companyId,
                pipelineId,
                cancellationToken);

            if (hasLeads)
            {
                throw new InvalidOperationException(
                    "Cannot delete this pipeline because Leads are associated with it.");
            }


            var hasDeals = await dealRepository.HasDealsInPipelineAsync(
               companyId,
               pipelineId,
               cancellationToken);

            if (hasDeals)
            {
                throw new InvalidOperationException(
                    "Cannot delete this pipeline because Deals are associated with it.");
            }

            await pipelineRepository.DeletePipelineAsync(
                pipeline,
                cancellationToken);

            return true;
        }
    }
}
