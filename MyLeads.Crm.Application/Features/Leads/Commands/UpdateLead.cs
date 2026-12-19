using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Leads.Commands
{
    public class UpdateLead(
        ILeadRepository leadRepository,
        IPipelineRepository pipelineRepository)
    {
        public async Task<LeadResponse?> ExecuteAsync(
           Guid leadId,
           UpdateLeadRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (leadId == Guid.Empty)
                throw new ArgumentException("Invalid Lead ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.FirstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(request.LastName))
                throw new ArgumentException("Last name is required.");

            if (request.PipelineId == Guid.Empty ||
              request.PipelineStageId == Guid.Empty)
            {
                throw new ArgumentException(
                    "Pipeline and stage are required.");
            }

            var lead = await leadRepository.GetByIdAsync(
              leadId,
              companyId,
              cancellationToken);

            if (lead is null)
                return null;

            if (lead.IsConverted)
                throw new InvalidOperationException(
                    "A converted Lead cannot be updated.");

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

            lead.FirstName = request.FirstName.Trim();
            lead.LastName = request.LastName.Trim();
            lead.Email = request.Email?.Trim();
            lead.Phone = request.Phone?.Trim();
            lead.CompanyName = request.CompanyName?.Trim();
            lead.JobTitle = request.JobTitle?.Trim();
            lead.PipelineId = pipeline.Id;
            lead.PipelineStageId = stage.Id;
            lead.Source = request.Source?.Trim();
            lead.Notes = request.Notes?.Trim();
            lead.UpdatedAtUtc = DateTime.UtcNow;

            await leadRepository.SaveChangesAsync(cancellationToken);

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
