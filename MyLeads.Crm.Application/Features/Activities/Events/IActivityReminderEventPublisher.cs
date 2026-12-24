using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Activities.Events
{
    public interface IActivityReminderEventPublisher
    {
        Task PublishAsync(
            ReminderDueEvent reminderEvent,
            CancellationToken cancellationToken = default);
    }
}
