using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class LeadResponse
    {
        public Guid Id { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string? Email { get; set; }
        public string? Phone { get; set; }

        public string? CompanyName { get; set; }
        public string? JobTitle { get; set; }

        public Guid PipelineId { get; set; }
        public Guid PipelineStageId { get; set; }

        public string? Source { get; set; }
        public string? Notes { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public bool IsConverted { get; set; }
        public DateTime? ConvertedAtUtc { get; set; }
    }
}
