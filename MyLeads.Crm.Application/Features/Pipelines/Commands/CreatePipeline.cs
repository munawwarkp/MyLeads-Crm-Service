using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Commands
{
    public class CreatePipeline(
        IPipelineRepository pipelineRepository)
    {
        public async Task<PipelineResponse> ExecuteAsync(
           CreatePipelineRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            // Validate company
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            // Validate pipeline name
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException(
                    "Pipeline name is required.");

            // Validate pipeline type
            if (!Enum.IsDefined(typeof(PipelineType), request.Type))
                throw new ArgumentException(
                    "Invalid pipeline type.");

            var alreadyExists = await pipelineRepository.ExistsByNameAndTypeAsync(
                companyId,
                request.Name.Trim(),
                request.Type,
                null,
                cancellationToken);

            if (alreadyExists)
            {
                throw new InvalidOperationException(
                    "A pipeline with this name and type already exists.");
            }

            // Create pipeline entity
            var pipeline = new Pipeline
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Name = request.Name.Trim(),
                Type = request.Type,
                IsDefault = false,
                IsActive = true
            };

            // Save pipeline
            var createdPipeline =
                await pipelineRepository.CreatePipelineAsync(
                    pipeline,
                    cancellationToken);


            // Return response
            return new PipelineResponse
            {
                Id = createdPipeline.Id,
                Name = createdPipeline.Name,
                Type = createdPipeline.Type,
                IsDefault = createdPipeline.IsDefault,
                IsActive = createdPipeline.IsActive,
                CreatedAtUtc = createdPipeline.CreatedAtUtc
            };

        }
    }
}
