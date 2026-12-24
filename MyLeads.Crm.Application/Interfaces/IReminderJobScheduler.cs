using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface IReminderJobScheduler
    {
        Task ScheduleAsync(
        Guid activityId,
        Guid companyId,
        DateTime reminderAtUtc);
    }
}
