using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface IDefaultPipelineService
    {
        Task CreateDefaultPipelinesAsync(
            Guid companyId,
            CancellationToken cancellationToken = default);
    }
}
