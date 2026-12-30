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

    }
}
