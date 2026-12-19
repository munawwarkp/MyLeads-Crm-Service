using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Domain.Entities
{
    public class DealStageHistory
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }

        public Guid DealId { get; set; }
        public Deal Deal { get; set; } = null!;

        public Guid? PreviousStageId { get; set; }

        public Guid NewStageId { get; set; }

        public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
