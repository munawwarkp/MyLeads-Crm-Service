using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Commands
{
    public class UpdatePipeline(IPipelineRepository pipelineRepository)
    {
        public async Task<PipelineResponse?> ExecuteAsync(
           Guid pipelineId,
           UpdatePipelineRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (pipelineId == Guid.Empty)
                throw new ArgumentException("Invalid pipeline ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.Name == null && request.IsActive == null)
                throw new ArgumentException("At least one field must be provided.");

            var existingPipeline = await pipelineRepository.
                GetByIdAsync(pipelineId,companyId, cancellationToken);

            if (existingPipeline is null)
                return null;

            

            if (request.Name != null)
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                    throw new ArgumentException("Pipeline name cannot be empty.");

                var alreadyExists =
                await pipelineRepository.ExistsByNameAndTypeAsync(
                    companyId,
                    request.Name.Trim(),
                    existingPipeline.Type,
                    pipelineId,
                    cancellationToken);

                if (alreadyExists)
                {
                    throw new InvalidOperationException(
                        "A pipeline with this name and type already exists.");
                }

                existingPipeline.Name = request.Name.Trim();
            }

            if (request.IsActive.HasValue)
            {
                existingPipeline.IsActive = request.IsActive.Value;
            } 
            
            existingPipeline.UpdatedAtUtc = DateTime.UtcNow;


            await pipelineRepository.SaveChangesAsync(cancellationToken);

            return new PipelineResponse
            {
                Id = existingPipeline.Id,
                Name = existingPipeline.Name,
                Type = existingPipeline.Type,
                IsDefault = existingPipeline.IsDefault,
                IsActive = existingPipeline.IsActive,
                CreatedAtUtc = existingPipeline.CreatedAtUtc
            };
        }
    }
}
