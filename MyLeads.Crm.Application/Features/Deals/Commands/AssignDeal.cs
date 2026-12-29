using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Deals.Commands
{
    public class AssignDeal(
        IDealRepository dealRepository,
        IIdentityMembershipClient identityMembershipClient)
    {
        public async Task<bool> ExecuteAsync(
          Guid dealId,
          AssignDealRequest request,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            if (dealId == Guid.Empty)
                throw new ArgumentException("Invalid Deal ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.AssignedToUserId == Guid.Empty)
                throw new ArgumentException("Assigned user ID is required.");

            var isActiveMember =
              await identityMembershipClient.IsActiveMemberAsync(
                  companyId,
                  request.AssignedToUserId,
                  cancellationToken);

            if (!isActiveMember)
            {
                throw new InvalidOperationException(
                    "The assigned user is not an active member of this company.");
            }

            var deal = await dealRepository.GetByIdAsync(
             dealId,
             companyId,
             cancellationToken);

            if (deal is null)
                return false;

            deal.AssignedToUserId = request.AssignedToUserId;
            deal.UpdatedAtUtc = DateTime.UtcNow;

            await dealRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
