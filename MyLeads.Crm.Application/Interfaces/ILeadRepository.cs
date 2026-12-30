using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface ILeadRepository
    {
        Task<Lead> CreateAsync(
            Lead lead,
            CancellationToken cancellationToken = default);

        Task<Lead?> GetByIdAsync(
            Guid leadId,
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task<(List<Lead> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            Guid? userId,
            int pageNumber, 
            int pageSize,
            string? search = null,
            Guid? pipelineId = null,
            Guid? stageId = null,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<bool> HasActiveLeadsInStageAsync(
            Guid companyId,
            Guid pipelineId,
            Guid stageId,
            CancellationToken cancellationToken = default);


        Task<bool> HasLeadsInPipelineAsync(
            Guid companyId,
            Guid pipelineId,
            CancellationToken cancellationToken = default);



        //dashboard

        Task<(int TotalLeads, int NewLeads, int ConvertedLeads)>
            GetDashboardSummaryAsync(
                Guid companyId,
                Guid? assignedToUserId,
                CancellationToken cancellationToken = default);

        Task<List<LeadStageCountResponse>> GetLeadCountsByStageAsync(
            Guid companyId,
            Guid pipelineId,
            Guid? assignedToUserId,
            CancellationToken cancellationToken = default);


        //global search
        Task<List<LeadSearchResult>> SearchLeadsAsync(
            Guid companyId,
            Guid? assignedToUserId,
            string searchTerm,
            int count = 5,
            CancellationToken cancellationToken = default);


    }

}
