using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class CreatePipelineStageRequest
    {
        public string Name { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public bool IsFinal { get; set; }   

        public decimal? Probability { get; set; }

        public DealOutcome? DealOutcome { get; set; }
    }
}
