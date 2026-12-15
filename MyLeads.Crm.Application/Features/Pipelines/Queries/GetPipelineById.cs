using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Queries
{
    public class GetPipelineById(
        IPipelineRepository pipelineRepository)
    {
        public async Task<PipelineResponse?> ExecuteAsync(
          Guid pipelineId,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            if (pipelineId == Guid.Empty)
                throw new ArgumentException("Invalid pipeline ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            var pipeline = await pipelineRepository.GetByIdAsync(
               pipelineId,
               companyId,
               cancellationToken);

            if (pipeline is null)
                return null;

            return new PipelineResponse
            {
                Id = pipeline.Id,
                Name = pipeline.Name,
                Type = pipeline.Type,
                IsDefault = pipeline.IsDefault,
                IsActive = pipeline.IsActive,
                CreatedAtUtc = pipeline.CreatedAtUtc
            };
        }
    }
}
