using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class UpdatePipelineRequest
    {
        public string? Name { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }
}
