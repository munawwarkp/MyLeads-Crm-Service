using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Lead.Commands
{
    public class CreateLead(
        ILeadRepository leadRepository,
        IPipelineRepository pipelineRepository)
    {
        public async Task<LeadResponse> ExecuteAsync(
          CreateLeadRequest request,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.FirstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(request.LastName))
                throw new ArgumentException("Last name is required.");

            if (request.PipelineId == Guid.Empty)
                throw new ArgumentException("Pipeline ID is required.");

            if (request.PipelineStageId == Guid.Empty)
                throw new ArgumentException("Pipeline stage ID is required.");

            var pipeline = await pipelineRepository.GetByIdAsync(
                request.PipelineId,
                companyId,
                cancellationToken);

            if (pipeline is null ||
               pipeline.Type != PipelineType.Lead ||
               !pipeline.IsActive)
            {
                throw new InvalidOperationException(
                    "Invalid or inactive Lead pipeline.");
            }

            var stage = await pipelineRepository.GetStageByIdAsync(
               companyId,
               request.PipelineId,
               request.PipelineStageId,
               cancellationToken);

            if (stage is null)
            {
                throw new InvalidOperationException(
                    "The selected stage does not belong to this pipeline.");
            }

            var lead = new MyLeads.Crm.Domain.Entities.Lead
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = request.Email?.Trim(),
                Phone = request.Phone?.Trim(),
                CompanyName = request.CompanyName?.Trim(),
                JobTitle = request.JobTitle?.Trim(),
                PipelineId = pipeline.Id,
                PipelineStageId = stage.Id,
                Source = request.Source?.Trim(),
                Notes = request.Notes?.Trim()
            };

            await leadRepository.CreateAsync(lead, cancellationToken);

            return new LeadResponse
            {
                Id = lead.Id,
                FirstName = lead.FirstName,
                LastName = lead.LastName,
                Email = lead.Email,
                Phone = lead.Phone,
                CompanyName = lead.CompanyName,
                JobTitle = lead.JobTitle,
                PipelineId = lead.PipelineId,
                PipelineStageId = lead.PipelineStageId,
                Source = lead.Source,
                Notes = lead.Notes,
                CreatedAtUtc = lead.CreatedAtUtc
            };

        }
    }
}
