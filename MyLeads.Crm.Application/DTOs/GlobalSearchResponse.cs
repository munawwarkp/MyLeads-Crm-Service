using MyLeads.Crm.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class GlobalSearchResponse
    {
        public List<LeadSearchResult> Leads { get; set; } = new();
        public List<ContactSearchResult> Contacts { get; set; } = new();
        public List<DealSearchResult> Deals { get; set; } = new();
    }

    public class LeadSearchResult
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? CompanyName { get; set; }
    }

    public class ContactSearchResult
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
    }

    public class DealSearchResult
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DealOutcome Outcome { get; set; }
    }
}
