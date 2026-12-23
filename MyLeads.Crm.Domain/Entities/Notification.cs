using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Domain.Entities
{
    public class Notification
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }

        //identity service own userid
        public Guid UserId { get; set; }

        public Guid? ActivityId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? ReadAtUtc { get; set; }
    }
}
