using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Worker.Jobs
{
    public class TestHangfireJob
    {
        private readonly ILogger<TestHangfireJob> logger;

        public TestHangfireJob(ILogger<TestHangfireJob> logger)
        {
            this.logger = logger;
        }

        public void Execute()
        {
            logger.LogInformation(
                "Hangfire test job executed successfully at: {Time}",
                DateTime.UtcNow);
        }
    }
}
