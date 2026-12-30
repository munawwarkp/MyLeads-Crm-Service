using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Dashboard.Queries
{
    public class GetUpcomingActivities(
        IActivityRepository activityRepository)
    {
        public async Task<List<UpcomingActivityResponse>> ExecuteAsync(
            Guid companyId,
            Guid? assignedToUserId,
            CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Valid companyId is required.");

            return await activityRepository.GetUpcomingActivitiesAsync(
                companyId,
                assignedToUserId,
                10,
                cancellationToken);
        }
    }
}
