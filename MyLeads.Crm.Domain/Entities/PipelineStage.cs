using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Domain.Entities
{
    public class PipelineStage
    {
        public Guid Id { get; set; }
        public Guid PipelineId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }

        public bool IsFinal { get; set; }
        public decimal? Probability { get; set; }
        //public StageOutcome Outcome { get; set; }
        public DealOutcome? DealOutcome { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Pipeline Pipeline { get; set; } = null!;
    }
}
