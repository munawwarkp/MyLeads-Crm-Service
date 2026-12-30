using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class DashboardSummaryResponse
    {
        public int TotalLeads { get; set; }
        public int NewLeads { get; set; }
        public int ConvertedLeads { get; set; }

        public int TotalDeals { get; set; }
        public int OpenDeals { get; set; }
        public int WonDeals { get; set; }
        public int LostDeals { get; set; }

        public decimal OpenPipelineValue { get; set; }
        public decimal WonRevenue { get; set; }
    }
}
