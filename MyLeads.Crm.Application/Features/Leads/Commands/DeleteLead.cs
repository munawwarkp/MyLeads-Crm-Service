using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Leads.Commands
{
    public class DeleteLead(ILeadRepository leadRepository)
    {
        public async Task<bool> ExecuteAsync(
           Guid leadId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (leadId == Guid.Empty)
                throw new ArgumentException("Invalid Lead ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            var lead = await leadRepository.GetByIdAsync(
              leadId,
              companyId,
              cancellationToken);

            if (lead is null)
                return false;

            if (lead.IsConverted)
                throw new InvalidOperationException(
                    "A converted Lead cannot be deleted.");

            lead.IsDeleted = true;
            lead.DeletedAtUtc = DateTime.UtcNow;

            await leadRepository.SaveChangesAsync(cancellationToken);

            return true;

        }
    }
}
