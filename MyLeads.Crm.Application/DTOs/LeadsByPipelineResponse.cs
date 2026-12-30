using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class LeadsByPipelineResponse
    {
        public Guid PipelineId { get; set; }
        public string PipelineName { get; set; } = string.Empty;
        public List<LeadStageCountResponse> Stages { get; set; } = new();
    }
}
