using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Leads.Queries
{
    public class GetLeadById(ILeadRepository leadRepository)
    {
        public async Task<LeadResponse?> ExecuteAsync(
           Guid leadId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            var lead = await leadRepository.GetByIdAsync(
               leadId,
               companyId,
               cancellationToken);

            if (lead is null)
                return null;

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
                CreatedAtUtc = lead.CreatedAtUtc,
                IsConverted = lead.IsConverted,
                ConvertedAtUtc = lead.ConvertedAtUtc
            };
        }
    }
}
