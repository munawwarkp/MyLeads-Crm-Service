using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.DTOs.Common;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Deals.Queries
{
    public class GetDeals(
        IDealRepository dealRepository)
    {
        public async Task<PagedResponse<DealResponse>> ExecuteAsync(
           Guid companyId,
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
                throw new ArgumentException("Page number must be greater than zero.");

            var (items, totalCount) = await dealRepository.GetAllAsync(
                companyId,
                pageNumber,
                pageSize,
                search,
                pipelineId,
                stageId,
                cancellationToken);

            return new PagedResponse<DealResponse>
            {
                Items = items.Select(d => new DealResponse
                {
                    Id = d.Id,
                    Name = d.Name,
                    Description = d.Description,
                    Amount = d.Amount,
                    PipelineId = d.PipelineId,
                    PipelineStageId = d.PipelineStageId,
                    ExpectedCloseDate = d.ExpectedCloseDate,
                    CreatedAtUtc = d.CreatedAtUtc,
                    ContactId = d.ContactId
                }).ToList(),

                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
