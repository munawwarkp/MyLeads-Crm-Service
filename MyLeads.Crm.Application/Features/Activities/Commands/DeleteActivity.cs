using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Activities.Commands
{
    public class DeleteActivity(
        IActivityRepository activityRepository)
    {
        public async Task<bool> ExecuteAsync(
           Guid activityId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (activityId == Guid.Empty)
                throw new ArgumentException("Invalid Activity ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            var activity = await activityRepository.GetByIdAsync(
                activityId,
                companyId,
                cancellationToken);

            if (activity is null)
                return false;

            activity.IsDeleted = true;
            activity.DeletedAtUtc = DateTime.UtcNow;
            activity.UpdatedAtUtc = DateTime.UtcNow;

            await activityRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
