using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class UpdateActivityRequest
    {
        public string? Subject { get; set; }
        public ActivityType? Type { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDateUtc { get; set; }
        public bool? IsCompleted { get; set; }
        public Guid? AssignedToUserId { get; set; }
        public int? ReminderMinutesBefore { get; set; }
        public bool ClearReminder { get; set; }
    }
}
