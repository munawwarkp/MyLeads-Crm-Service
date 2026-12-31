using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class CreateNoteRequest
    {
        public string? Title { get; set; }
        public string Content { get; set; } = string.Empty;
        public Guid? LeadId { get; set; }
        public Guid? ContactId { get; set; }
        public Guid? DealId { get; set; }
    }
}
