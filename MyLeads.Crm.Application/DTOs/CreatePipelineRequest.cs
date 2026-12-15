using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class CreatePipelineRequest
    {
        public string Name { get; set; } = string.Empty;

        public PipelineType Type { get; set; }
    }
}
