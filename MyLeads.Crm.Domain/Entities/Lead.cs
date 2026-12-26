using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Domain.Entities
{
    public class Lead
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string? Email { get; set; }
        public string? Phone { get; set; }

        public string? CompanyName { get; set; }
        public string? JobTitle { get; set; }

        public Guid PipelineId { get; set; }
        public Pipeline Pipeline { get; set; } = null!;

        public Guid PipelineStageId { get; set; }
        public PipelineStage PipelineStage { get; set; } = null!;

        public string? Source { get; set; }
        public string? Notes { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }

        public bool IsConverted { get; set; }
        public DateTime? ConvertedAtUtc { get; set; }

        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAtUtc { get; set; }

        public Guid? AssignedToUserId { get; set; }
    }
}
