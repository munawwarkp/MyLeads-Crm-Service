using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class DealsByOutcomeResponse
    {
        public DealOutcome Outcome { get; set; }
        public int DealCount { get; set; }
    }
}
