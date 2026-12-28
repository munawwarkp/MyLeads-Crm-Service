using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface IIdentityMembershipClient
    {
        Task<bool> IsActiveMemberAsync(
           Guid companyId,
           Guid userId,
           CancellationToken cancellationToken = default);
    }
}
