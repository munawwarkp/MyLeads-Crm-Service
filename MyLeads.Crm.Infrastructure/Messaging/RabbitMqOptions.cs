using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Messaging
{
    public class RabbitMqOptions
    {
        public string Host { get; set; } = string.Empty;

        public int Port { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
