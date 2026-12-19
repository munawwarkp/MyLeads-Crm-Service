using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Deals.Commands
{
    public class DeleteDeal(
        IDealRepository dealRepository)
    {
        public async Task<bool> ExecuteAsync(
          Guid dealId,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            if (dealId == Guid.Empty)
                throw new ArgumentException("Invalid Deal ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid company ID.");

            var deal = await dealRepository.GetByIdAsync(
              dealId,
              companyId,
              cancellationToken);

            if (deal is null)
                return false;

            deal.IsDeleted = true;
            deal.DeletedAtUtc = DateTime.UtcNow;

            await dealRepository.SaveChangesAsync(cancellationToken);

            return true;

        }
    }
}
