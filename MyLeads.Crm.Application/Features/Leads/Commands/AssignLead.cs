using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Leads.Commands
{
    public class AssignLead(
        ILeadRepository leadRepository,
        IIdentityMembershipClient identityMembershipClient)
    {
        public async Task<bool> ExecuteAsync(
          Guid leadId,
          AssignLeadRequest request,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            if (leadId == Guid.Empty)
                throw new ArgumentException("Invalid Lead ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.AssignedToUserId == Guid.Empty)
                throw new ArgumentException("Assigned user ID is required.");

            var isActiveMember = await identityMembershipClient.IsActiveMemberAsync(
                companyId,
                request.AssignedToUserId,
                cancellationToken);

            if (!isActiveMember)
            {
                throw new InvalidOperationException(
                    "The assigned user is not an active member of this company.");
            }

            var lead = await leadRepository.GetByIdAsync(
             leadId,
             companyId,
             cancellationToken);

            if (lead is null)
                return false;

            if (lead.IsConverted)
                throw new InvalidOperationException(
                    "A converted Lead cannot be assigned.");

            lead.AssignedToUserId = request.AssignedToUserId;
            lead.UpdatedAtUtc = DateTime.UtcNow;

            await leadRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
