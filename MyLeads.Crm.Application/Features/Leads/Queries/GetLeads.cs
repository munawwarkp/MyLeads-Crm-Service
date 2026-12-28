using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.DTOs.Common;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Leads.Queries
{
    public class GetLeads(
        ILeadRepository leadRepository)
    {
        public async Task<PagedResponse<LeadResponse>> ExecuteAsync(
            Guid companyId,
            Guid? userId,
            int pageNumber, 
            int pageSize,
            string? search = null,
            Guid? pipelineId = null,
            Guid? stageId = null,
            CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (pageNumber < 1)
                throw new ArgumentException("Page number must be at least 1.");

            //if (pageSize < 1 || pageSize > 100)
            //    throw new ArgumentException("Page size must be between 1 and 100.");

            var (leads, totalCount) = await leadRepository.GetAllAsync(
               companyId,
               userId,
               pageNumber,
               pageSize,
               search,
               pipelineId,
               stageId,
               cancellationToken);

            var items = leads.Select(lead => new LeadResponse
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
            }).ToList();

            return new PagedResponse<LeadResponse>
            {
                Items = items,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }

}
