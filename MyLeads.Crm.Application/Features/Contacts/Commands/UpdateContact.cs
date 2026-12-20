using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Contacts.Commands
{
    public class UpdateContact(
        IContactRepository contactRepository)
    {
        public async Task<ContactResponse?> ExecuteAsync(
           Guid contactId,
           UpdateContactRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (contactId == Guid.Empty)
                throw new ArgumentException("Invalid Contact ID.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            if (request is null)
                throw new ArgumentNullException(nameof(request));

            var contact = await contactRepository.GetByIdAsync(
               contactId,
               companyId,
               cancellationToken);

            if (contact is null)
                return null;

            if (request.FirstName is not null)
            {
                if (string.IsNullOrWhiteSpace(request.FirstName))
                    throw new ArgumentException("First name cannot be empty.");

                contact.FirstName = request.FirstName.Trim();
            }

            if (request.LastName is not null)
            {
                if (string.IsNullOrWhiteSpace(request.LastName))
                    throw new ArgumentException("Last name cannot be empty.");

                contact.LastName = request.LastName.Trim();
            }

            if (request.Email is not null)
                contact.Email = request.Email.Trim();

            if (request.Phone is not null)
                contact.Phone = request.Phone.Trim();

            if (request.JobTitle is not null)
                contact.JobTitle = request.JobTitle.Trim();

            contact.UpdatedAtUtc = DateTime.UtcNow;

            await contactRepository.SaveChangesAsync(cancellationToken);

            return new ContactResponse
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                Phone = contact.Phone,
                JobTitle = contact.JobTitle,
                CreatedAtUtc = contact.CreatedAtUtc
            };

        }
    }
}
