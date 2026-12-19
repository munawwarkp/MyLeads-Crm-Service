using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Domain.Entities
{
    //records the exceptional action of reopening a closed Deal, including its mandatory reason.
    public class DealReopenHistory
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }

        public Guid DealId { get; set; }

        public Deal Deal { get; set; } = null!;

        public Guid PreviousStageId { get; set; }

        public Guid NewStageId { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTime ReopenedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
