using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class DealStageHistoryResponse
    {
        public Guid Id { get; set; }

        public Guid DealId { get; set; }

        public Guid? PreviousStageId { get; set; }

        public Guid NewStageId { get; set; }

        public DateTime ChangedAtUtc { get; set; }
    }
}
