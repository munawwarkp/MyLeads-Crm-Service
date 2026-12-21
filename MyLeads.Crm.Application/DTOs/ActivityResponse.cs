using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class ActivityResponse
    {
        public Guid Id { get; set; }

        public string Subject { get; set; } = string.Empty;

        public ActivityType Type { get; set; }

        public string? Description { get; set; }

        public DateTime? DueDateUtc { get; set; }

        public bool IsCompleted { get; set; }

        public Guid? LeadId { get; set; }

        public Guid? ContactId { get; set; }

        public Guid? DealId { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? UpdatedAtUtc { get; set; }
    }
}
