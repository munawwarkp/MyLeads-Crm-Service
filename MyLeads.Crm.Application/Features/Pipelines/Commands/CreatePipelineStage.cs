using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Pipelines.Commands
{
    public class CreatePipelineStage(
        IPipelineRepository pipelineRepository)
    {
        public async Task<PipelineStageResponse> ExecuteAsync(
          Guid pipelineId,
          CreatePipelineStageRequest request,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Stage name is required.");

            if (request.Name.Trim().Length > 100)
                throw new ArgumentException(
                    "Stage name cannot exceed 100 characters.");

            if (request.DisplayOrder < 0)
                throw new ArgumentException(
                    "Display order cannot be negative.");

            if (request.Probability.HasValue &&
           (request.Probability < 0 || request.Probability > 100))
            {
                throw new ArgumentException(
                    "Probability must be between 0 and 100.");
            }

            if (request.DealOutcome.HasValue &&
               !Enum.IsDefined(typeof(DealOutcome), request.DealOutcome.Value))
            {
                throw new ArgumentException("Invalid Deal outcome.");
            }

            var pipeline = await pipelineRepository.GetPipelineWithStagesAsync(
               pipelineId,
               companyId,
               cancellationToken);

            if (pipeline is null)
                throw new KeyNotFoundException("Pipeline not found.");

            // Validate stage outcome based on pipeline type.
            if (pipeline.Type == PipelineType.Lead &&
                request.DealOutcome.HasValue)
            {
                throw new ArgumentException(
                    "Lead pipeline stages cannot have a Deal outcome.");
            }

            if (pipeline.Type == PipelineType.Deal)
            {
                if (request.IsFinal && !request.DealOutcome.HasValue)
                {
                    throw new ArgumentException(
                        "A final Deal stage must have a Won or Lost outcome.");
                }

                if (!request.IsFinal && request.DealOutcome.HasValue)
                {
                    throw new ArgumentException(
                        "Only final Deal stages can have a Deal outcome.");
                }
            }


            if (pipeline.Type == PipelineType.Deal &&
                request.IsFinal &&
                pipeline.Stages.Any(s =>
                    s.IsFinal &&
                    s.DealOutcome == request.DealOutcome))
            {
                throw new InvalidOperationException(
                    $"A final stage with outcome '{request.DealOutcome}' already exists.");
            }


            if (pipeline.Stages.Any(s =>
               s.Name.Equals(
                   request.Name.Trim(),
                   StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "A stage with this name already exists in this pipeline.");
            }

            var stage = new PipelineStage
            {
                Id = Guid.NewGuid(),
                PipelineId = pipeline.Id,
                Name = request.Name.Trim(),
                DisplayOrder = request.DisplayOrder,
                IsFinal = request.IsFinal,
                Probability = request.Probability,
                DealOutcome = request.DealOutcome
            };

            await pipelineRepository.CreateStageAsync(
             stage,
             cancellationToken);

            await pipelineRepository.SaveChangesAsync(
                cancellationToken);

            return new PipelineStageResponse
            {
                Id = stage.Id,
                PipelineId = stage.PipelineId,
                Name = stage.Name,
                DisplayOrder = stage.DisplayOrder,
                IsFinal = stage.IsFinal,
                Probability = stage.Probability,
                DealOutcome = stage.DealOutcome,
                CreatedAtUtc = stage.CreatedAtUtc
            };
        }
    }
}
