using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class UpdateNoteRequest
    {
        public string? Title { get; set; }
        public string Content { get; set; } = string.Empty;
    }
}
