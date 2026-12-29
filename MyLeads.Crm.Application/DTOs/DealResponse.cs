using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class DealResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Amount { get; set; }

        public Guid PipelineId { get; set; }

        public Guid PipelineStageId { get; set; }

        public DateTime? ExpectedCloseDate { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public Guid? ContactId { get; set; }
        //public StageOutcome Outcome { get; set; }
        public DealOutcome Outcome { get; set; }
        public string? LostReason { get; set; }
        public DateTime? ClosedAtUtc { get; set; }
    }
}
