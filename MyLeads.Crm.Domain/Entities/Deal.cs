using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Domain.Entities
{
    public class Deal
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public decimal Amount { get; set; }

        public Guid PipelineId { get; set; }
        public Pipeline Pipeline { get; set; } = null!;

        public Guid PipelineStageId { get; set; }
        public PipelineStage PipelineStage { get; set; } = null!;

        public DateTime? ExpectedCloseDate { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }

        public Guid? ContactId { get; set; }
        public Contact? Contact { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAtUtc { get; set; }

        public Guid? AssignedToUserId { get; set; }
    }
}
