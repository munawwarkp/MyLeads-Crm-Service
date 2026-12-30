using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class LeadStageCountResponse
    {
        public Guid StageId { get; set; }
        public string StageName { get; set; } = string.Empty;
        public int LeadCount { get; set; }
    }
}
