using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface IPipelineRepository
    {
        Task<Pipeline> CreatePipelineAsync(
           //Guid companyId,
           //CreatePipelineRequest request,
           Pipeline pipeline,
           CancellationToken cancellationToken = default);

        Task<bool> ExistsByNameAndTypeAsync(
            Guid companyId,
            string name,
            PipelineType type,
            Guid? excludePipelineId = null,
            CancellationToken cancellationToken = default);

        Task<List<Pipeline>> GetAllByCompanyIdAsync(
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task<Pipeline?> GetByIdAsync(
            Guid pipelineId,
            Guid companyId,
            CancellationToken cancellationToken = default);
        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<PipelineStage?> GetStageByIdAsync(
            Guid companyId,
            Guid pipelineId,
            Guid stageId,
            CancellationToken cancellationToken = default);

        Task<Pipeline?> GetPipelineWithStagesAsync(
            Guid pipelineId,
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task<PipelineStage> CreateStageAsync(
            PipelineStage stage,
            CancellationToken cancellationToken = default);

        Task<List<PipelineStage>> GetStagesByPipelineIdAsync(
            Guid pipelineId,
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task DeleteStageAsync(
            PipelineStage stage,
            CancellationToken cancellationToken = default);

        Task DeletePipelineAsync(
            Pipeline pipeline,
            CancellationToken cancellationToken = default);

        //Task<Pipeline?> UpdateAsync(
        //    Pipeline pipeline,
        //    CancellationToken cancellationToken = default);
    }
}
