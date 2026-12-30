using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class ReorderPipelineStagesRequest
    {
        public List<Guid> StageIds { get; set; } = new();

    }
}
