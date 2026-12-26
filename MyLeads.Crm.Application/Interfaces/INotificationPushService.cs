using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface INotificationPushService
    {
        Task SendNotificationAsync(
            Guid companyId,
            Guid userId,
            object notification);
    }
}
