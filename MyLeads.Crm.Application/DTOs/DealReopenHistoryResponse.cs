using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class DealReopenHistoryResponse
    {
        public Guid Id { get; set; }

        public Guid DealId { get; set; }

        public Guid PreviousStageId { get; set; }

        public Guid NewStageId { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTime ReopenedAtUtc { get; set; }
    }
}
