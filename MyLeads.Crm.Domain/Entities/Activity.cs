using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Domain.Entities
{
    public class Activity
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }

        public string Subject { get; set; } = string.Empty;

        public ActivityType Type { get; set; }

        public string? Description { get; set; }

        public DateTime? DueDateUtc { get; set; }

        public bool IsCompleted { get; set; }
        public DateTime? CompletedAtUtc { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAtUtc { get; set; }

        public Guid? LeadId { get; set; }
        public Lead? Lead { get; set; }

        public Guid? ContactId { get; set; }
        public Contact? Contact { get; set; }

        public Guid? DealId { get; set; }
        public Deal? Deal { get; set; }
        public bool IsDeleted { get; set; }

        public DateTime? DeletedAtUtc { get; set; }

        public int? ReminderMinutesBefore { get; set; }
        public Guid? AssignedToUserId { get; set; }

        public DateTime? ReminderScheduledAtUtc { get; set; }

        public DateTime? ReminderSentAtUtc { get; set; }
        public ReminderStatus? ReminderStatus { get; set; }
        public string? ReminderJobId { get; set; }
    }

}
