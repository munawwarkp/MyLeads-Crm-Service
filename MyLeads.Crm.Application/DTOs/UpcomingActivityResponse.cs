using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class UpcomingActivityResponse
    {
        //why include related ids
        //The frontend can use them to navigate to the corresponding Lead, Contact or Deal
        //when the user clicks an activity.

        public Guid Id {  get; set; }
        public string Subject { get; set; } = string.Empty;

        public ActivityType Type { get; set; }

        public DateTime DueDateUtc { get; set; }

        public Guid? AssignedToUserId { get; set; }

        public Guid? LeadId { get; set; }

        public Guid? ContactId { get; set; }

        public Guid? DealId { get; set; }
    }
}
