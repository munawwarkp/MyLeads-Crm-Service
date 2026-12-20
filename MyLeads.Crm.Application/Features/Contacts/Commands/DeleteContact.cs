using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Contacts.Commands
{
    public class DeleteContact(
        IContactRepository contactRepository)
    {
        public async Task<bool> ExecuteAsync(
           Guid contactId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (contactId == Guid.Empty)
                throw new ArgumentException("Invalid Contact ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            var contact = await contactRepository.GetByIdAsync(
                contactId,
                companyId,
                cancellationToken);

            if (contact is null)
                return false;

            contact.IsDeleted = true;
            contact.DeletedAtUtc = DateTime.UtcNow;

            await contactRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}

