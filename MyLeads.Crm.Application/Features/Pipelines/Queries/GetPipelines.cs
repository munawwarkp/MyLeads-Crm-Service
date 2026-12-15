using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Queries
{
    public class GetPipelines(
        IPipelineRepository pipelineRepository)
    {
        public async Task<List<PipelineResponse>> ExecuteAsync(
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            var pipelines =
              await pipelineRepository.GetAllByCompanyIdAsync(
                  companyId,
                  cancellationToken);

            return pipelines.Select(p => new PipelineResponse
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.Type,
                IsDefault = p.IsDefault,
                IsActive = p.IsActive,
                CreatedAtUtc = p.CreatedAtUtc
            }).ToList();
        }
    }
}
