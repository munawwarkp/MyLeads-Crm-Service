using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface IDealRepository
    {
        Task<Deal> CreateAsync(
           Deal deal,
           CancellationToken cancellationToken = default);

        Task<Deal?> GetByIdAsync(
            Guid dealId,
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task<(List<Deal> Items, int TotalCount)> GetAllAsync(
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

        Task AddStageHistoryAsync(
            DealStageHistory history,
            CancellationToken cancellationToken = default);

        Task<List<DealStageHistory>> GetStageHistoryAsync(
            Guid dealId,
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task AddReopenHistoryAsync(
            DealReopenHistory history,
            CancellationToken cancellationToken = default);

        Task<List<DealReopenHistory>> GetReopenHistoryAsync(
            Guid dealId,
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task<bool> HasActiveDealsInStageAsync(
            Guid companyId,
            Guid pipelineId,
            Guid stageId,
            CancellationToken cancellationToken = default);
    }
}
