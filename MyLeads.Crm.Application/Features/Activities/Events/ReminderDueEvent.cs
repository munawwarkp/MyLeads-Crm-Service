using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Activities.Events
{
    public class ReminderDueEvent
    {
        public Guid EventId { get; set; }

        public Guid ActivityId { get; set; }

        public Guid CompanyId { get; set; }
    }
}
