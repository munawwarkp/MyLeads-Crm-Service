using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.DTOs
{
    public class UpdateContactRequest
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? JobTitle { get; set; }
    }
}
