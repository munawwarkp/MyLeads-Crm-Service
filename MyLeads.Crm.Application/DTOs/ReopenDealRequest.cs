using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class ReOpenDealRequest
    {
        //When reopening a Won or Lost Deal, we need to specify where it should return.
        public Guid TargetStageId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
