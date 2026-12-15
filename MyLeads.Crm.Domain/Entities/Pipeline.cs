using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Domain.Entities
{
    public class Pipeline
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public PipelineType Type { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }

        //navigation property
        public ICollection<PipelineStage> Stages { get; set; } = new List<PipelineStage>();

    }
}
